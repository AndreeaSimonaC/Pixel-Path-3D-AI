# Standalone Blender mesh generator. No scene selection or file save operations.
import bpy, math, json, os
from math import sin,cos,pi
from collections import defaultdict
root='D:/Pixel-Path-3D-AI'
assert not bpy.data.filepath or bpy.data.filepath.replace('\\','/').startswith(root+'/')
groups=defaultdict(lambda:([],[]))
def box(c,x,y,z,w,h,d,a=0):
 v,f=groups[c]
 n=len(v)
 for k in (-1,1):
  for i,j in [(-1,-1),(1,-1),(1,1),(-1,1)]:
   v.append((x+(cos(a)*w*i-sin(a)*d*j)/2,y+(sin(a)*w*i+cos(a)*d*j)/2,z+k*h/2))
 for face in [(3,2,1,0),(4,5,6,7),(0,1,5,4),(1,2,6,5),(2,3,7,6),(3,0,4,7)]:
  f.append(tuple(n+i for i in face))
def ring(c,r,z,w,h,n=96):
 for i in range(n):
  a=i*2*pi/n
  box(c,-r*sin(a),r*cos(a),z,2*(r+w*.51)*math.tan(pi/n)+.001,h,w,a)
ring(3,2,0,4,.06)
ring(3,2,3.55,4,.05)
ring(2,3.7,1.8,.12,3.6,32)
for i in range(32):
 a=(i+.5)*pi/16
 box(1,-3.63*sin(a),3.63*cos(a),1.79,.019,3.32,.031,a)
for z in [.07,3.47]:ring(7,3.59,z,.05,.024)
ring(13,.26,3.47,.52,.04)
ring(3,.51,.14,1.02,.24)
ring(0,1,.26,.038,.045)
for i in range(4):ring(4,.93-i*.121,.272+i*.003,.025,.02)
for s in [-1,1]:
 a=-s*.85
 def shelf(c,x,y,z,w,h,d):
  box(c,s*2.35+x*cos(a)-y*sin(a),2.02+x*sin(a)+y*cos(a),z,w,h,d,a)
 for z in [.68,1.49,2.25]:
  shelf(12,0,0,z,1.95,.055,.42)
  shelf(4,0,-.2,z-.033,1.93,.017,.024)
 for i in range(7):
  h=.24+.05*(i%3)
  shelf([5,0,7,10,13,6,11][i],s*(.25+i*.08),0,.71+h/2,.073,h,.18)
 for x,z in [(-.68*s,.71),(.68*s,1.52)]:
  shelf(11,x,0,z+.087,.22,.174,.21)
  shelf(8,x,0,z+.36,.09,.38,.09)
  for t in [-1,1]:
   shelf(8,x+t*.08,0,z+.29,.11,.06,.065)
   shelf(8,x+t*.13,0,z+.35,.06,.16,.065)
 for i in range(22):
  shelf(7 if i%4==0 else 8,s*(.76+.06*sin(i*1.6)),-.25,2.31-i*.034,.085,.064,.071)
 if s<0:
  for x,c in [(-.25,4),(.28,11)]:
   z=1.52
   for t in [-1,1]:
    shelf(c,x+t*.075,0,z+.083,.086,.165,.11)
    shelf(c,x+t*.168,0,z+.232,.07,.155,.095)
   shelf(c,x,0,z+.24,.25,.175,.15)
   shelf(10,x,-.081,z+.24,.145,.09,.02)
   shelf(c,x,0,z+.435,.36,.19,.18)
   for t in [-1,1]:shelf(7,x+t*.084,-.095,z+.44,.045,.077,.022)
   shelf(3,x,0,z+.56,.018,.08,.018)
   shelf(10,x,0,z+.606,.092,.03,.065)
  shelf(3,.09,0,1.02,.72,.6,.08)
  shelf(0,.09,-.05,1.02,.65,.53,.03)
  for c,x,z,w,h in [(8,.09,.82,.65,.13),(10,.29,1.17,.09,.09),(3,0,.95,.055,.2),(9,0,1.1,.22,.16),(13,-.1,1.22,.19,.05)]:shelf(c,x,-.08,z,w,h,.025)
 else:
  shelf(10,0,0,2.41,.4,.25,.24)
  shelf(10,-.1,0,2.64,.25,.22,.24)
  shelf(3,-.13,-.13,2.66,.044,.044,.03)
  shelf(4,-.24,-.05,2.58,.15,.055,.24)
out=[]
for c,(v,f) in groups.items():
 m=bpy.data.meshes.new('T15_'+str(c))
 m.from_pydata(v,[],f);m.update();m.calc_loop_triangles()
 out.append(dict(color=c,points=[dict(x=round(p.co.x,5),y=round(p.co.z,5),z=round(p.co.y,5)) for p in m.vertices],indices=[i for t in m.loop_triangles for i in reversed(t.vertices[:])]))
 bpy.data.meshes.remove(m)
with open(root+'/Assets/Path/Resources/Studio.json','w') as stream:json.dump(dict(groups=out),stream,separators=(',',':'))
print(len(out),sum(len(g['indices'])//3 for g in out))

