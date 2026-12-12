# AI 入门许愿机 · DSH 桌面教室

群里聊了半天，今天到底谁要交什么？从这段群聊开始，看看同一份材料换一种问法，怎样从泛泛的总结变成可以执行的待办。

## 前四课可以离线体验

1. 对照两份回答，找出谁提了建议、谁真的答应去做。
2. 从看通知、备考、写作、英语、论文、会议、生活选择、整理文件和做小工具中任选一项。每项有材料、提问、示例回答和核对方法。
3. 做五道选择题，看看什么时候对话就够了，什么时候该找原文、用计算器或让 DSH 动手。
4. 填写手头材料、目标、输出和限制，生成一条自己能用的请求。示例为预写内容，不会自动发送。

第 5 课起进入 DSH 文件实操。让它从六行虚构成绩中找出缺失值，核对计算规则，再交回一份能检查的表格。

## 开始使用

[下载 Windows 桌面预览版 v3.0.0-preview.1](https://github.com/AFOGSHEEP/AI-Starter-Kit/releases/download/v3.0.0-preview.1/AI-Starter-Kit-Windows.zip) · [版本说明](https://github.com/AFOGSHEEP/AI-Starter-Kit/releases/tag/v3.0.0-preview.1)

Windows 10/11 x64，.NET Framework 4.8。拿到桌面包后解压，双击 **AI-Starter-Kit.exe**。源码用户运行 `build.cmd`，再打开 `dist`。详见[启动说明](启动说明.txt)。

| 步骤 | 在哪里做 | 通过的标志 |
| --- | --- | --- |
| 准备 | 教室检测默认安装目录。缺少时从 [Node.js 官网](https://nodejs.org/zh-cn/download) 安装 Windows LTS MSI，保留 npm | Node ≥ 24.9.0，教室能读到 DSH 版本 |
| 连接 | 教室启动 [DeepSeek Harness](https://github.com/deepseek-ai/deepseek-harness)，在 DSH 设置 → 模型填入[平台密钥](https://platform.deepseek.com/api_keys) | 选中练习工作区后能发消息 |
| 只读 | 在 DSH 发送第一轮，自己对照成绩.csv | 6 行记录，04 号 B 组得分为空 |
| 写入 | 确认排除缺失值，发送第二轮 | 同目录生成 UTF-8 的结果.csv |
| 验收 | 回教室第 8 步 | 原表文本未变，A 组 3 人均分 70，B 组 2 人均分 80 |

## 教室做了什么

- 用 WinForms 调用本机程序，使用 npm 官方源将 `@deepseek-ai/dsh@0.2.2-rc.5` 安装在当前用户的专用目录。首次安装需要联网，已有的全局 DSH 不参与本课。
- 以练习目录启动 DSH，设置独立 DSH_HOME，绑定 127.0.0.1 的可用端口。由 DSH 打开官方 Web UI。教室只保存当前页面和练习路径，不接收密钥。
- 新练习创建新目录。检查器只检查原表文本和结果的指定字段，不审计其他文件或命令。它针对本课的简单逗号分隔数字表，不能处理任意 Excel 工作簿。
- 退出前等任务结束。再次启动可继续上次练习。卸载前先备份需要的结果，妥善处理本机配置和平台密钥。

## 上手后

把任务拆成输入、允许的动作、输出格式和检查标准。做文献对比时先验一条引文，处理会议记录时先核一个负责人，批量改名前先看冲突清单。教室第 9 步有可复制的示例。

[官方使用指南](https://github.com/deepseek-ai/deepseek-harness/blob/master/docs/user/guide/index.zh.md) · [安全说明](https://github.com/deepseek-ai/deepseek-harness/blob/master/SAFETY.zh.md) · [计费规则](https://api-docs.deepseek.com/zh-cn/quick_start/pricing)

## 开发与验证

Windows x64 运行 build.cmd，再用 PowerShell 运行 tests/check.ps1。离线体验在 src/Intro.cs，界面与进程管理在 src/Desk.cs，练习生成、版本判断和验收在 src/Lab.cs。legacy 保留早期实现，桌面包不包含它。MIT 许可，第三方软件按其自身许可分发。
