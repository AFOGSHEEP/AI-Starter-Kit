using System;
using System.IO;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks;

partial class Desk : Form {
 static readonly Color Ink=Color.FromArgb(26,46,63), Green=Color.FromArgb(0,110,94);
 readonly string root=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"AIStarterKit");
 string work="",node="",npm="",runtime,cli,save;
 Process server;
 Button[] tabs=new Button[10];
 Panel page=new Panel();
 Label status;
 int current,y;
 bool busy;
 [STAThread] static void Main(){
  Application.EnableVisualStyles();
  Application.SetCompatibleTextRenderingDefault(false);
  try{Application.Run(new Desk());}catch(Exception ex){MessageBox.Show(ex.Message,"AI 入门许愿机");}
 }
 Label LabelAt(Control parent,string s,int x,int top,int w,int h,float size,Color color,bool bold=false){
  var l=new Label{Text=s,Location=new Point(x,top),Size=new Size(w,h),ForeColor=color,Font=new Font("Microsoft YaHei UI",size,bold?FontStyle.Bold:FontStyle.Regular),UseMnemonic=false};
  parent.Controls.Add(l);return l;
 }
 Button Btn(Control parent,string s,int x,int top,int w,Action act,bool primary=false){
  var b=new Button{Text=s,Location=new Point(x,top),Size=new Size(w,42),FlatStyle=FlatStyle.Flat,BackColor=primary?Green:Color.FromArgb(229,239,237),ForeColor=primary?Color.White:Ink,Cursor=Cursors.Hand};
  b.FlatAppearance.BorderSize=0;
  b.Click+=(o,e)=>{try{act();}catch(Exception ex){Info(ex.Message);}};
  parent.Controls.Add(b);return b;
 }
 Desk(){
  Text="AI 入门许愿机   /   DeepSeek Harness";Font=new Font("Microsoft YaHei UI",10);
  AutoScaleMode=AutoScaleMode.None;StartPosition=FormStartPosition.CenterScreen;
  ClientSize=new Size(960,656);AutoScroll=true;BackColor=Color.White;
  Directory.CreateDirectory(root);runtime=Path.Combine(root,"dsh-"+Lab.Release);
  cli=Path.Combine(runtime,@"node_modules\@deepseek-ai\dsh\lib\bin.js");
  save=Path.Combine(root,"progress.txt");
  if(File.Exists(save)){
   var a=File.ReadAllLines(save);
   if(a.Length>=2&&Directory.Exists(a[0])&&Path.GetDirectoryName(a[0])==root)work=a[0];
   if(a.Length==3&&a[2]=="intro")int.TryParse(a[1],out current);
  }
  var side=new Panel{Size=new Size(222,656),BackColor=Ink};Controls.Add(side);
  LabelAt(side,"AI 入门许愿机",20,19,200,40,17,Color.White,true);
  LabelAt(side,"DSH   /   实践教室",23,64,192,30,10,Color.LightSeaGreen);
  string[] names={"为什么学 AI","九种用法","该用什么工具","我的第一个愿望","准备环境","启动与连接","先读，再动手","检查交付","换成你的任务","费用与排错"};
  for(int i=0;i<10;i++){int k=i;tabs[i]=Btn(side,(i+1).ToString("D2")+"     "+names[i],14,106+i*42,194,()=>ShowPage(k));tabs[i].Height=39;}
  Btn(side,"打开练习文件夹",14,536,194,()=>{Ensure();Open(work);});
  Btn(side,"DSH 官方指南  ↗",14,590,194,()=>Open("https://github.com/deepseek-ai/deepseek-harness/blob/master/docs/user/guide/index.zh.md"));
  page.SetBounds(251,24,690,510);page.AutoScroll=true;Controls.Add(page);
  status=LabelAt(this,"",254,546,672,93,10,Green);
  ShowPage(current>=0&&current<10?current:0);
  if(current<4)Info("前四课可离线体验，无需安装 DSH。示例均为预先编写，不会发起模型请求。");
  FormClosing+=(o,e)=>{
   if(busy){Info("正在处理环境，请等当前操作结束后再退出。");e.Cancel=true;return;}
   if(Running&&MessageBox.Show("退出会停止本次启动的 DSH。请先等任务完成。确定退出？","退出教室",MessageBoxButtons.YesNo)!=DialogResult.Yes){e.Cancel=true;return;}
   Stop();
  };
 }
 bool Running{get{return server!=null&&!server.HasExited;}}
 void Stop(){if(Running){var old=server;server=null;old.Kill();}}
 void Remember(){File.WriteAllLines(save,new[]{work,current.ToString(),"intro"});}
 void Info(string s){status.Text=s;}
 void Open(string target){Process.Start(new ProcessStartInfo(target){UseShellExecute=true});}
 void Ensure(){if(!Directory.Exists(work)){work=Lab.NewLab(root);Remember();}}
 void Copy(string s){Clipboard.SetText(s);Info("已复制。切换到 DSH，检查粘贴内容后再发送。");}
 void TextBlock(string s,int h=68){LabelAt(page,s,3,y,650,h,11,Ink);y+=h;}
 void Row(string label,Action a,string second=null,Action b=null){
  Btn(page,label,3,y,295,a,true);if(second!=null)Btn(page,second,310,y,292,b);y+=60;
 }
 void ShowPage(int k){
  if(!busy)Info(k==7?"点击检查后，验收结果会显示在这里。":"");
  current=k;Remember();page.SuspendLayout();page.AutoScrollPosition=Point.Empty;
  while(page.Controls.Count>0)page.Controls[0].Dispose();
  for(int i=0;i<10;i++){tabs[i].BackColor=i==k?Green:Ink;tabs[i].ForeColor=i==k?Color.White:Color.LightGray;}
  LabelAt(page,(k<4?"体验课":"实践课")+"    /    "+(k+1).ToString("D2")+"     ──────     DEEPSEEK HARNESS",3,6,660,30,10,Green,true);
  string[] titles={"群里聊了半天，今天我该做什么？","从你熟悉的一件事开始","这件事值得交给 AI 吗？","轮到你来许个愿","让电脑准备好运行 DSH","把模型接到你的练习目录","先让它指出缺了哪一格","一份能打开的表，答案就对吗？","把愿望写成能验收的任务","控制花费，定位卡点"};
  LabelAt(page,titles[k],0,43,667,55,19,Ink,true);y=110;
  if(k<4)Intro(k);
  else if(k==4){
   TextBlock("第一份任务只用六行虚构成绩。你会让 DSH 读表、找空值、写出分组结果，再由本程序独立检查。已有环境可以直接检测。");
   Row("检测 Node.js 和 DSH",()=>Prepare(false),"Node.js 官网下载  ↗",()=>Open("https://nodejs.org/zh-cn/download"));
   TextBlock("在官网选 Windows、LTS、安装程序 (.msi)，保留 npm 和默认目录。要求 Node.js 24.9.0 或更新。安装完成后重新检测。",75);
   Row("从官方 npm 源安装 DSH",()=>Prepare(true),"查看官方项目  ↗",()=>Open("https://github.com/deepseek-ai/deepseek-harness"));
   TextBlock("本课固定使用 "+Lab.Release+" 预览版，独立安装到当前用户目录。首次下载需要联网。已安装本课版本可跳过。");
   Row("下一步    →    启动与连接",()=>ShowPage(5));
  }else if(k==5){
   Ensure();
   TextBlock("DSH 是能读写文件、运行命令的助手。点击启动后，等默认浏览器打开本机界面。练习时保持教室开启。");
   Row("启动 DSH",Start,"停止本次 DSH",()=>{Stop();Info("本次服务已停止，可重新启动。");});
   TextBlock("在开放平台登录并创建 API Key。它能使用你的账户余额，只粘贴到 DSH 的「设置 → 模型」并保存。别发进对话、截图或练习文件。",76);
   Row("DeepSeek 开放平台  ↗",()=>Open("https://platform.deepseek.com/api_keys"),"复制练习目录路径",()=>Copy(work));
   TextBlock("在 DSH 点「选择工作区」，添加并选中这个目录。工作区用于定位文件，不保证隔离系统。遇到无关的权限请求先拒绝。\r\n"+work,103);
   Row("下一步    →    读表",()=>ShowPage(6));
  }else if(k==6){
   Ensure();TextBlock("第一轮只让它观察。复制到 DSH 的新会话，等它回答后，打开原表对照。");
   TextBlock(Lab.TaskText,70);Row("复制第一轮 · 只读",()=>Copy(Lab.TaskText));
   TextBlock("应有 6 行数据，04 号在 B 组，得分为空。它若说成了 0，让它重读第 5 行（含表头）。核对无误后，在同一会话发送第二轮。",75);
   TextBlock(Lab.Follow,97);Row("复制第二轮 · 写结果",()=>Copy(Lab.Follow),"去验收    →",()=>ShowPage(7));
  }else if(k==7){
   Ensure();TextBlock("等 DSH 完成后再检查。程序会读取下方目录的原表和结果，核对表头、组别、人数和均分。\r\n"+work,100);
   Row("检查 结果.csv",()=>Info(Lab.Check(work)),"打开练习目录",()=>Open(work));
   TextBlock("反例    /    把缺考当零分，B 组就变成 (90 + 0 + 70) ÷ 3 ≈ 53.33。排除缺考后得到 80。一个空格足以反转两组的排名。",80);
   TextBlock("检查失败时，把下方提示发给 DSH，要求它只修正结果。重新练习会保留旧目录，记得回到 DSH 切换工作区。",78);
   Row("新建另一份练习",()=>{work=Lab.NewLab(root);ShowPage(5);Info("请重新选择新目录，旧练习已保留。");},"继续    →    真实任务",()=>ShowPage(8));
  }else if(k==8){
   TextBlock("先单独建一个目录，放入可分享的脱敏副本，再到 DSH 切换工作区。下面的任务都可以修改文件名后使用。");
   Template("文献对照","只读两篇论文，列出研究对象、样本量、方法和局限。每项标文件名、页码和原句，缺失写未报告。无法解析就停下，不联网。先展示一行让我核查。");
   Template("会议纪要","只读会议记录.txt。提取事项、负责人、期限和原句，未明确的标待确认。先展示草稿，经我确认后新建待办.csv，不发邮件。");
   Template("批量改名","列出当前目录的文件，按日期拟定新名字。用旧名、新名、是否冲突三列预览。只给方案，禁止实际改名、删除或移动。");
  }else{
   TextBlock("费用    /    输入包括你发的材料和工具返回的内容，输出包括模型生成的内容。Token 是计量单位。按平台列出的各类用量乘对应单价再相加，注意每百万的单位。",88);
   Row("查看官方价格  ↗",()=>Open("https://api-docs.deepseek.com/zh-cn/quick_start/pricing"),"查看账户用量  ↗",()=>Open("https://platform.deepseek.com/usage"));
   TextBlock("控制成本    /    先试一页，核对用量再处理一批。长会话可能遗漏开头约束。换会话前保存已核实的结论、来源和待办，再重申禁止事项。",85);
   TextBlock("输入框灰色先检查工作区。认证失败检查模型与密钥，余额不足去平台核对。若密钥泄露，立即在平台撤销并更换。",74);
   TextBlock("浏览器没打开？先确认安装完成，查看下方状态。关闭标签页不会停止服务。回到第 6 步停止再启动。文件乱码时让 DSH 重新输出 UTF-8 CSV。",92);
  }
  page.ResumeLayout();
 }
 void Template(string name,string s){TextBlock(s,69);Row("复制  ·  "+name,()=>Copy(s));}
 bool FindNode(){
  foreach(string dir in new[]{Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),"nodejs"),Path.Combine(Environment.GetEnvironmentVariable("ProgramW6432")??"C:\\Program Files","nodejs"),Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Programs","nodejs")}){
   string n=Path.Combine(dir,"node.exe"),m=Path.Combine(dir,@"node_modules\npm\bin\npm-cli.js");
   if(File.Exists(n)&&File.Exists(m)){node=n;npm=m;return true;}
  }
  return false;
 }
 ProcessStartInfo Config(string args,string dir){
  var pi=new ProcessStartInfo(node,args){UseShellExecute=false,CreateNoWindow=true,WorkingDirectory=dir,RedirectStandardOutput=true,RedirectStandardError=true};
  pi.EnvironmentVariables["DSH_HOME"]=Path.Combine(root,"profile");
  pi.EnvironmentVariables["PATH"]=Path.GetDirectoryName(node)+";"+Environment.GetEnvironmentVariable("PATH");
  return pi;
 }
 string Run(string args,int seconds){
  using(var p=Process.Start(Config(args,runtime))){
   var output=p.StandardOutput.ReadToEndAsync();var error=p.StandardError.ReadToEndAsync();
   if(!p.WaitForExit(seconds*1000)){p.Kill();throw new Exception("操作超时，请检查网络后重试。");}
   if(p.ExitCode!=0){
    string code=System.Text.RegularExpressions.Regex.Match(error.Result,@"(?:code |error )(E[A-Z0-9_]+)").Groups[1].Value;
    throw new Exception("执行失败 "+code+"。检查官网版 Node、可用磁盘空间和 npm 官方源连接，然后重试安装。");
   }
   return output.Result.Trim();
  }
 }
 async void Prepare(bool install,bool launch=false){
  if(busy||Running){Info("已有任务在运行。需要重启时，先停止本次 DSH。");return;}
  busy=true;
  try{
   if(!FindNode()){Info("默认位置未找到 Node.js 和 npm。请从官网使用默认路径安装 Windows LTS 版。");return;}
   Directory.CreateDirectory(runtime);
   if(!File.Exists(Path.Combine(runtime,"package.json")))File.WriteAllText(Path.Combine(runtime,"package.json"),"{\"private\":true}");
   Info(install?"正在从 registry.npmjs.org 下载 DSH 和依赖，请稍候…":"正在检测环境…");
   string ver=await Task.Run(()=>Run("--version",10));
   if(!Lab.Supported(ver)){Info("检测到 "+ver+"，请安装至少 24.9.0 的 Node.js。");return;}
   if(install)await Task.Run(()=>Run("\""+npm+"\" install --prefix \""+runtime+"\" --registry=https://registry.npmjs.org --no-audit --no-fund @deepseek-ai/dsh@"+Lab.Release,900));
   if(!File.Exists(cli)){Info("Node.js "+ver+" 可用。请到第 5 步安装本课 DSH。");return;}
   string version=await Task.Run(()=>Run("\""+cli+"\" --version",30));
   if(!version.Contains(Lab.Release)){Info("DSH 版本不匹配，请回到第 5 步重新安装。");return;}
   Info("环境就绪    /    Node.js "+ver+"    ·    DSH "+Lab.Release);
   if(launch)Boot();
  }catch(Exception e){Info(e.Message);}finally{busy=false;}
 }
 void Start(){Prepare(false,true);}
 void Boot(){
  Ensure();
  var p=new Process{StartInfo=Config("\""+cli+"\" web --host 127.0.0.1 --port 0",work),EnableRaisingEvents=true};
  server=p;
  p.OutputDataReceived+=(s,e)=>{
   if(e.Data!=null&&e.Data.Contains("http://127.0.0.1:")&&IsHandleCreated)
    BeginInvoke(new Action(()=>{if(server==p&&Running)Info("DSH 已启动。请在浏览器中选择工作区，保持本程序开启。");}));
  };
  p.ErrorDataReceived+=(s,e)=>{};
  p.Exited+=(s,e)=>{if(IsHandleCreated)BeginInvoke(new Action(()=>{if(server==p)Info("DSH 已退出。若未主动停止，请检查安装和版本后重试。");}));};
  Info("正在启动本机服务，请稍候…");
  try{p.Start();p.BeginOutputReadLine();p.BeginErrorReadLine();}catch{server=null;throw;}
 }
}
