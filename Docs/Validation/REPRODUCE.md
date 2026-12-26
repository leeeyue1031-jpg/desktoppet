# 验证复现

先关闭使用本项目的 Unity 编辑器。使用 D:/unity/6000.0.25f1c1/Editor/Unity.exe；以下每条完成后再执行下一条。

```powershell
& 'D:/unity/6000.0.25f1c1/Editor/Unity.exe' -batchmode -nographics -projectPath 'E:/unityproject/DesktopPet' -runTests -testPlatform EditMode -testResults 'E:/unityproject/DesktopPet/Docs/Validation/editmode.xml' -logFile 'E:/unityproject/DesktopPet/Docs/Validation/editmode.log'
& 'D:/unity/6000.0.25f1c1/Editor/Unity.exe' -batchmode -nographics -projectPath 'E:/unityproject/DesktopPet' -runTests -testPlatform PlayMode -testResults 'E:/unityproject/DesktopPet/Docs/Validation/playmode.xml' -logFile 'E:/unityproject/DesktopPet/Docs/Validation/playmode.log'
& 'D:/unity/6000.0.25f1c1/Editor/Unity.exe' -batchmode -nographics -quit -buildTarget Win64 -projectPath 'E:/unityproject/DesktopPet' -executeMethod DesktopPet.Editor.PrototypeBuilder.BuildWindows -logFile 'E:/unityproject/DesktopPet/Docs/Validation/windows-build.log'
& 'D:/unity/6000.0.25f1c1/Editor/Unity.exe' -batchmode -nographics -quit -buildTarget Android -projectPath 'E:/unityproject/DesktopPet' -executeMethod DesktopPet.Editor.PrototypeBuilder.BuildAndroid -logFile 'E:/unityproject/DesktopPet/Docs/Validation/android-build.log'
```

批处理日志的 Process 返回与构建结果要分别检查；Windows Unity 启动器有时立即返回，需等待 Unity 进程退出，并检查 XML/result、BUILD_OK 与产物。

`Momo.exe --pet-smoke --pet-preview` 使用独立临时存档，生成 smoke.png 后退出。截图采用主动离屏渲染，验证宠物和 UI，不代表桌面 OS 合成/透明/点击穿透已验证。

`player-native.log` 保留最初隐藏运行的诊断。隐藏窗口不是桌面交互验证环境；真实窗口需要手动验证。测试命令不会购买服务或上传按键数据。

最终 EditMode XML 为 Passed 11/11；该批处理编辑器写出结果并进入退出清理后持续占用 CPU，已结束本次测试进程（53404）。这不是测试断言失败，但编辑器退出未自然完成。
