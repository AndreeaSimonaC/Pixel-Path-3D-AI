using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Hands;
using UnityEngine.XR;
namespace PixelPath
{
    public partial class Studio : MonoBehaviour
    {
        readonly List<XRHandSubsystem> sources = new();
        Transform[] gloves = new Transform[2], wrists = new Transform[2];
        bool[] armed = new bool[2], held = new bool[2];
        Transform hover;
        Transform[] rays = new Transform[2];
        Material oldMat;
        bool dragging;
        int dragHand;
        void Update()
        {
            try
            {
                if (playing)
                {
                    tick += Time.deltaTime * 24 * C.speed;
                    if (tick >= C.duration)
                    {
                        if (C.loop)
                            tick %= C.duration;
                        else
                        {
                            tick = C.duration;
                            playing = false;
                            Rebuild();
                        }
                    }
                    Poses();
                }
                if (hover)
                    hover.GetComponent<Renderer>().sharedMaterial = oldMat;
                hover = null;
                cursor.gameObject.SetActive(false);
                if (XRSettings.isDeviceActive)
                {
                    var head = InputDevices.GetDeviceAtXRNode(XRNode.Head);
                    if (head.TryGetFeatureValue(UnityEngine.XR.CommonUsages.centerEyePosition, out var pos))
                        eye.transform.localPosition = pos;
                    if (head.TryGetFeatureValue(UnityEngine.XR.CommonUsages.centerEyeRotation, out var rot))
                        eye.transform.localRotation = rot;
                    SubsystemManager.GetSubsystems(sources);
                    if (sources.Count > 0 && sources[0].running)
                    {
                        Hand(sources[0].leftHand, 0);
                        Hand(sources[0].rightHand, 1);
                    }
                    else
                    {
                        Hand(default, 0);
                        Hand(default, 1);
                    }
                }
                else if (Mouse.current != null)
                {
                    var m = Mouse.current;
                    if (m.rightButton.isPressed)
                    {
                        var e = eye.transform.eulerAngles;
                        var d = m.delta.ReadValue();
                        eye.transform.rotation = Quaternion.Euler(Mathf.Clamp(Mathf.DeltaAngle(0, e.x) - d.y * .18f, -75, 75), e.y + d.x * .18f, 0);
                    }
                    Pointer(eye.ScreenPointToRay(m.position.ReadValue()), m.leftButton.wasPressedThisFrame, m.leftButton.isPressed, -1);
                }
            }
            catch (Exception e) { message = e.Message; playing = dragging = false; Rebuild(); }
        }
        bool Joint(XRHand h, XRHandJointID id, out Pose pose)
        {
            if (h.GetJoint(id).TryGetPose(out pose))
            {
                pose.position = eye.transform.parent.TransformPoint(pose.position);
                return true;
            }
            return false;
        }
        bool Pinch(int side, float distance)
        {
            if (distance > .035f)
            {
                armed[side] = true;
                held[side] = false;
            }
            if (!armed[side] || distance >= .021f)
                return false;
            armed[side] = false;
            held[side] = true;
            return true;
        }
        void Hand(XRHand h, int side)
        {
            if (!h.isTracked || !Joint(h, XRHandJointID.IndexTip, out var index) || !Joint(h, XRHandJointID.ThumbTip, out var thumb) || !Joint(h, XRHandJointID.Palm, out var palm))
            {
                if (rays[side])
                    rays[side].gameObject.SetActive(false);
                if (wrists[side])
                    wrists[side].gameObject.SetActive(false);
                held[side] = armed[side] = false;
                if (gloves[side])
                    gloves[side].gameObject.SetActive(false);
                if (dragHand == side)
                    dragging = false;
                return;
            }
            var root = gloves[side];
            if (!root)
            {
                root = gloves[side] = Node("Glove", transform, Vector3.zero);
                for (int i = 0; i < 17; i++)
                    Solid(root, Vector3.zero, Vector3.one, i == 1 || i >= 2 && (i - 2) % 3 == 1 ? 7 : i >= 2 && (i - 2) % 3 == 2 ? 13 : 0, PrimitiveType.Sphere);
            }
            root.gameObject.SetActive(true);
            if (!root.GetChild(0).GetComponent<Renderer>().sharedMaterial.Equals(objectPaint[0]))
                for (int i = 0; i < 17; i++)
                    root.GetChild(i).GetComponent<Renderer>().sharedMaterial = objectPaint[i == 1 || i >= 2 && (i - 2) % 3 == 1 ? 7 : i >= 2 && (i - 2) % 3 == 2 ? 14 : 0];
            root.GetChild(0).SetPositionAndRotation(palm.position, palm.rotation);
            root.GetChild(0).localScale = new Vector3(.093f, .043f, .117f);
            root.GetChild(1).gameObject.SetActive(false);
            if (wrists[side])
                wrists[side].gameObject.SetActive(false);
            if (Joint(h, XRHandJointID.Wrist, out var wrist))
            {
                root.GetChild(1).gameObject.SetActive(true);
                root.GetChild(1).SetPositionAndRotation(wrist.position, wrist.rotation);
                root.GetChild(1).localScale = new Vector3(.079f, .045f, .017f);
                if (wrists[side])
                {
                    var t = wrists[side];
                    t.gameObject.SetActive(true);
                    t.position = wrist.position + Vector3.up * .116f;
                    t.rotation = Quaternion.LookRotation(t.position - eye.transform.position);
                }
            }
            for (int j = 0; j < 5; j++)
            {
                for (int n = 0; n < 3; n++)
                    root.GetChild(2 + 3 * j + n).gameObject.SetActive(false);
                var id = new[] { XRHandJointID.ThumbTip, XRHandJointID.IndexTip, XRHandJointID.MiddleTip, XRHandJointID.RingTip, XRHandJointID.LittleTip }[j];
                if (!Joint(h, id, out var tip) || !Joint(h, (XRHandJointID)((int)id - 2), out var joint))
                    continue;
                var delta = tip.position - joint.position;
                for (int k = 0; k < 3; k++)
                {
                    var t = root.GetChild(2 + 3 * j + k);
                    t.gameObject.SetActive(true);
                    t.SetPositionAndRotation(joint.position + delta * (k == 0 ? .23f : k == 1 ? .68f : .86f), Quaternion.LookRotation(delta));
                    t.localScale = k == 0 ? new Vector3(.022f, .023f, delta.magnitude) : k == 1 ? new Vector3(.023f, .023f, .012f) : new Vector3(.017f, .017f, .021f);
                }
            }
            bool press = Pinch(side, Vector3.Distance(index.position, thumb.position));
            var point = index.position;
            var shoulder = eye.transform.position + Vector3.down * .19f + eye.transform.right * (side == 0 ? -.16f : .16f);
            var ray = new Ray(point, (point - shoulder).normalized);
            if (!rays[side])
                rays[side] = Solid(transform, point, Vector3.one, 12);
            var beam = rays[side];
            beam.gameObject.SetActive(true);
            float length = Physics.Raycast(ray, out var contact, 4) ? contact.distance : .4f;
            beam.SetPositionAndRotation(ray.GetPoint(length * .5f), Quaternion.LookRotation(ray.direction));
            beam.localScale = new Vector3(.0017f, .0017f, length);
            Pointer(ray, press, held[side], side);
        }
        void InvokeAction(Action a)
        {
            message = "";
            playing = false;
            a();
            Rebuild();
        }
        void Pointer(Ray ray, bool press, bool down, int side)
        {
            if (dragging && dragHand == side)
            {
                if (!down || !rail)
                {
                    dragging = false;
                    return;
                }
                if (new Plane(rail.forward, rail.position).Raycast(ray, out float d))
                    Seek((rail.InverseTransformPoint(ray.GetPoint(d)).x / 1.25f + .5f) * C.duration);
                return;
            }
            Transform hit = null;
            Vector3 at = ray.origin, normal = Vector3.up;
            if (side >= 0)
                foreach (var c in Physics.OverlapSphere(ray.origin, .017f))
                {
                    if (actions.ContainsKey(c.transform) || objects.ContainsKey(c.name))
                    {
                        hit = c.transform;
                        if (actions.ContainsKey(hit))
                            break;
                    }
                }
            bool near = hit;
            if (!hit && Physics.Raycast(ray, out var info, 7))
            {
                hit = info.transform;
                at = info.point;
                normal = info.normal;
            }
            if (hit && actions.TryGetValue(hit, out var a))
            {
                cursor.gameObject.SetActive(true);
                cursor.position = at;
                cursor.localScale = Vector3.one * .013f;
                if (!hover)
                {
                    hover = hit;
                    oldMat = hit.GetComponent<Renderer>().sharedMaterial;
                    hit.GetComponent<Renderer>().sharedMaterial = mats[0];
                }
                if (!press)
                    return;
                if (hit == rail)
                {
                    dragging = true;
                    dragHand = side;
                    Seek((rail.InverseTransformPoint(at).x / 1.25f + .5f) * C.duration);
                }
                else
                    InvokeAction(a);
                return;
            }
            if (page != "work" || playing)
                return;
            if (tool != 0)
            {
                if (!hit || !objects.ContainsKey(hit.name))
                    return;
                cursor.gameObject.SetActive(true);
                cursor.position = at;
                cursor.localScale = Vector3.one * .018f;
                if (press)
                    InvokeAction(() => { var p = D.parts.Find(x => x.id == hit.name); if (tool == 1) Remove(p); else { selected = p.id; tab = 2; } });
                return;
            }
            Vector3 local;
            var hand = board.InverseTransformPoint(ray.origin);
            if (side >= 0 && !near && mode != 2 && Mathf.Abs(hand.x) <= D.dimensions.x * .5f && Mathf.Abs(hand.z) <= D.dimensions.z * .5f && hand.y >= 0 && hand.y < D.dimensions.y)
                local = hand - Origin;
            else if (near || mode == 1 && hit)
                local = board.InverseTransformPoint(at + normal * Unit * .52f) - Origin;
            else if (mode == 2)
                local = board.InverseTransformPoint(side < 0 ? ray.GetPoint(range) : ray.origin) - Origin;
            else
            {
                if (!new Plane(Vector3.up, board.position + Vector3.up * (layer + .5f) * Unit).Raycast(ray, out float d))
                    return;
                local = board.InverseTransformPoint(ray.GetPoint(d)) - Origin;
            }
            if (shape == 0)
            {
                local = Vector3Int.RoundToInt(local);
                for (int i = 0; i < 3; i++)
                    if (local[i] < 0 || local[i] >= D.dimensions[i])
                        return;
            }
            else if (local.magnitude > 100)
                return;
            cursor.position = board.TransformPoint(local + Origin);
            cursor.localScale = Vector3.one * Unit * .36f;
            cursor.gameObject.SetActive(true);
            if (press)
                InvokeAction(() =>
                {
                    var p = new Part { shape = shape, color = color, pose = Frame.At(local) };
                    session.Change(() => D.parts.Add(p));
                    selected = p.id;
                });
        }
    }
}


