---
type: system
layer: reference
---
# Android build and device checks
Confirmed scenes: VRStudio_Walkin, Modeling_Main, Animation_Main. Android active, Development Build was enabled for a reported test APK. Verify OpenXR and hand tracking settings, scene list and package compatibility before building. Keep generated APK outside source control. Record build log and test status.

Prior real blocker: ADB server version 31 vs client 41, port 5037 occupied by Huawei HiSuite hwtransport.exe; device detection intermittent. Earlier device connected successfully; latest attempt no devices listed and Unity complained about SDK/ADB. On experimental machine, use Unity's configured SDK platform-tools, inspect port owner, close conflicting service with owner permission, check cable/data mode/developer mode/USB authorization. Do not kill unrelated processes or modify drivers automatically. Device Manager virtual monitor/audio devices alone do not prove ADB connection. Record compile, APK build, install and headset runtime as separate milestones.
