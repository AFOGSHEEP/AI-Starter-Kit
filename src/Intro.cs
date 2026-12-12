using System;
using System.Windows.Forms;
using System.Drawing;

partial class Desk {
 int example,quiz;
 string[] draft={"一段小组讨论记录","让没参会的同学知道接下来要做什么","每行写一件事、负责人、截止时间和原句","没定的标待确认，不要自行分配任务"};
 static readonly string[][] cases={
 new[]{"看通知 · 分清谁需要做什么","周五 17 点前交报名表。参加答辩的同学另交讲稿，时间另行通知。","我只报名，不参加答辩。请分出我必须做的事、可以忽略的事和还没公布的信息。每项附原句。","周五 17 点前交报名表。你不用交讲稿。讲稿提交时间未公布。","核对条件词“参加答辩的同学”。如果把两份材料都列为必交，就提醒它重新判断适用对象。"},
 new[]{"备考 · 找到自己卡住的那一步","我把二进制 1011 乘 4 写成了 10110000，因为觉得乘几就补几个零。","先指出我的规则错在哪，用十进制验证。再出一道类似题，只给题目，等我回答。","4 等于 2 的平方，所以左移两位得到 101100。原数是 11，结果是 44。试试把 101 乘 8。","把结果换回十进制。这里假定有足够位数。练习答案为 101000，先自己算再看。"},
 new[]{"写作 · 把一句抱怨变成请求","你怎么又没发文件？我下午还要汇总。","写一条发给同学的短消息。保留下午汇总的原因，语气友好，别替我编具体截止时间。","我下午要汇总，方便把文件发我一下吗？如果还没准备好，也请告诉我大概什么时候能发，谢谢！","有没有擅自承诺、指责或增加时间限制？读出声，改成自己平时的说话方式再发。"},
 new[]{"英语 · 练到自己会用","I look forward to hear from you.","指出一句里最值得改的地方，解释原因，再换成面试场景让我造一句。先别给练习答案。","改为 I look forward to hearing from you. 这里的 to 是介词，后接动名词。试着表达“我期待与您见面”。","新句中应该出现 meeting。查词典例句核对搭配，再让它只改你写错的部分。"},
 new[]{"读论文 · 看清证据能支持什么","摘要节选（虚构）  招募 48 人，36 人完成随访。完成者自评睡眠改善。","列出招募人数、随访人数和研究局限。逐项附原文，区分作者所说和你的推断。","招募 48 人，完成 36 人。由此算出 12 人未完成。摘要没交代退出原因，也没说是否有对照组。","摘要没写对照组，不能推断整篇论文没有对照组。引用前回原文核对数字和页码。"},
 new[]{"开会 · 把聊天压成待办","小林说周三发问卷。小周问要不要做海报。大家说下次再定。","把已承诺和讨论中的事分开，列负责人、时间与依据。不要替任何人认领任务。","已确认｜小林，周三发问卷。待定｜是否做海报，负责人和交付日期均未确认。","提建议的人不一定负责执行。要求它指出“谁承诺了什么”的原句。"},
 new[]{"生活 · 比较两个选择","自习室甲每次 18 元，单程 30 分钟。乙每次 26 元，单程 10 分钟。每周去 3 次。","分别算每周花费和往返时间，列算式。告诉我多付多少钱能省一小时，不替我选。","甲每周 54 元、180 分钟。乙每周 78 元、60 分钟。多花 24 元省 2 小时，相当于每小时 12 元。","核对是否算了往返。要不要多花这笔钱，取决于你当天更缺时间还是预算。"},
 new[]{"整理文件 · 先预览再批量处理","练习目录里有 讲义.pdf、讲义(1).pdf、第一章笔记.txt。","仅列出改名前后对照表。保留扩展名，标记可能重名的文件。不得移动、删除或覆盖。","讲义.pdf → 01-讲义.pdf。讲义(1).pdf → 02-讲义(1).pdf。第一章笔记.txt → 03-第一章笔记.txt。","文件名相似不代表内容相同。对话里只能根据所给清单拟方案，真要操作时先用副本和 DSH 试两份。"},
 new[]{"做一个小工具 · 把重复计算交给程序","每周都要把几次测验的正确题数换算成百分比。","设计一个离线正确率计算器。输入答对题数和总题数，显示一位小数。先列测试样例，等我确认再写程序。","答对 7 题，共 8 题 → 87.5%。总题数为 0 时提示重新输入。答对 9 题、共 8 题时拒绝计算。","用自己能心算的例子先验收。若要实际生成文件，可在空目录让 DSH 写程序，不用开放其他目录。"}
 };
 static readonly string[][] questions={
 new[]{"要把“明天下午开会”改得更礼貌。","直接对话","安装 DSH", "0","把原句、收件人和语气告诉模型就够了。为了改一句话，安装工具反而多花时间。"},
 new[]{"想知道学校今天有没有临时调整报名时间。","相信流畅的回答","先找学校最新公告","1","模型可能给出过期信息。先核对发布部门、日期和适用对象，再让 AI 从公告中提取变化。"},
 new[]{"每周要整理 30 份同格式的文件并生成新表。","让 DSH 先试两份副本","逐份复制到聊天框","0","重复读写文件时，智能体能调用工具。先核对两个样本和输出位置，再决定是否扩大范围。"},
 new[]{"只想算一次 128 × 36，手边有计算器。","先写一段详细提示词","直接用计算器","1","这类规则明确、结果唯一的小任务，计算器更省事。要弄懂怎么算，可以让 AI 解释拆分方法。"},
 new[]{"同事给了你含姓名、电话的内部表，没说能否外传。","直接交给联网模型","先确认授权，用虚构样本","1","程序在电脑上运行，模型服务仍可能收到内容。先用虚构数据验证流程，真实材料按单位要求处理。"}
 };
 void Block(string title,string body){
  LabelAt(page,title,3,y,640,26,10,Green,true);y+=27;
  int h;using(var font=new Font("Microsoft YaHei UI",11))h=TextRenderer.MeasureText(body, font,new Size(630,1000),TextFormatFlags.WordBreak|TextFormatFlags.NoPrefix).Height+16;
  TextBlock(body,h);
 }
 void Intro(int k){
  if(k==0){
   Block("你刚打开群聊，发现自己错过了 99 条消息","小林说：“我周三把问卷发出去。”小周问：“要不要做张海报？”组长说：“海报下次再定。今天先把题目给我。”");
   Block("如果只问“总结一下”，你可能得到这样的答案","大家讨论了问卷和海报，接下来需要推进相关工作。");
   Block("试试看，换个问法会怎样？","你需要知道今天该做什么。点下面的按钮比较两种回答。这是离线示例，无需账号。");
   Row("换个问法，看具体结果",()=>ShowComparison(),"去看更多场景    →",()=>ShowPage(1));
   TextBlock("为什么值得学？你可以把整理、改写、举例这些费时的步骤交给 AI，把精力留给判断信息是否可靠、下一步该怎么做。",85);
  }else if(k==1){
   var list=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Location=new Point(3,y),Width=625};
   foreach(var c in cases)list.Items.Add(c[0]);list.SelectedIndex=example;
   list.SelectedIndexChanged+=(s,e)=>{example=list.SelectedIndex;ShowPage(1);};page.Controls.Add(list);y+=45;
   var item=cases[example];
   Block("手头的材料",item[1]);Block("可以这样问",item[2]);Block("示例回答 · 离线展示",item[3]);Block("你来把关",item[4]);
   Row("复制材料和问题",()=>{Clipboard.SetText(item[2]+"\r\n材料如下。\r\n"+item[1]);Info("可粘贴到你常用的 AI 对话中，比较它和示例哪里不同。");},"再看一个场景",()=>{example=(example+1)%cases.Length;ShowPage(1);});
   Row("下一课    →    该用什么工具",()=>ShowPage(2));
  }else if(k==2){
   Block("普通对话能做什么？","这里说的 AI 主要指能根据上下文生成内容的模型。给它材料，它可以解释、改写、比较，也可能编出很像真的细节。答案写得顺，不代表查过事实。");
   Block("什么时候值得装 DSH？","普通文字对话可以提出文件改名方案。DSH 这类智能体还能调用工具，读取目录、执行改名、检查结果。多了行动能力，就要先约定哪些操作需要你确认。");
   var q=questions[quiz];Block("你会怎么选   "+(quiz+1)+" / "+questions.Length,q[0]);
   Row(q[1],()=>Answer(0),q[2],()=>Answer(1));
   Row("下一题",()=>{quiz=(quiz+1)%questions.Length;ShowPage(2);},"写下自己的愿望    →",()=>ShowPage(3));
  }else{
   TextBlock("选一件你最近反复做的小事。修改下面四行，生成可以直接拿去试的请求。这里只在本机拼接文字，不会发送给模型。",62);
   string[] fields={"现有材料","希望解决","交付形式","限制条件"};
   for(int i=0;i<4;i++){
    int j=i;LabelAt(page,fields[i],3,y+4,92,32,10,Green,true);
    var box=new TextBox{Text=draft[i],Location=new Point(98,y),Width=535};
    box.TextChanged+=(s,e)=>draft[j]=box.Text;page.Controls.Add(box);y+=46;
   }
   Row("预览并复制我的请求",BuildWish,"想让 AI 操作文件    →",()=>ShowPage(4));
   TextBlock("只想改写或学习？复制后粘到已有的 AI 对话，再补上脱敏材料就可以。拿不准有没有帮上忙，就算一算提问、核对和返工一共花了多久。",92);
  }
 }
 void Answer(int n){
  var q=questions[quiz];bool ok=q[3]==n.ToString();
  if(MessageBox.Show(q[4]+"\r\n\r\n"+(quiz==questions.Length-1?"进入我的愿望？":"继续下一题？"),ok?"选得合适":"再想一下成本和风险",MessageBoxButtons.YesNo)==DialogResult.Yes){
   if(quiz==questions.Length-1){quiz=0;ShowPage(3);}else{quiz++;ShowPage(2);}
  }
 }
 void ShowComparison(){
  MessageBox.Show("换成这样问\r\n按今天要做、已经有人承诺、还没定三类列出。没说负责人就写待确认。\r\n\r\n示例回答\r\n今天｜把题目交给组长。谁来交，待确认。\r\n已承诺｜小林周三发问卷。\r\n未决定｜是否制作海报。小周只提了建议。\r\n\r\n现在你只需要回群里追问一句：“今天的题目由谁汇总提交？”\r\n\r\n关键在于告诉它你读完要做什么。信息不足时，留一个问号比猜一个名字有用。","同一段话，换一种问法");
 }
 void BuildWish(){
  foreach(string s in draft)if(string.IsNullOrWhiteSpace(s)){Info("请补齐四项。没有额外限制时可填“无”。");return;}
  string t="我有"+draft[0]+"。我希望"+draft[1]+"。\r\n请按这个要求输出："+draft[2]+"。\r\n请遵守："+draft[3]+"。\r\n信息不足时先问我，先给一个样例，等我确认后再继续。";
  if(MessageBox.Show(t+"\r\n\r\n复制到剪贴板？","我的第一条请求",MessageBoxButtons.YesNo)==DialogResult.Yes){Clipboard.SetText(t);Info("已复制。请自行补上可分享的材料，检查后再发送。");}
 }
}
