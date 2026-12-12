using System;
using System.IO;
using System.Text;
using System.Linq;

public static class Lab {
 public const string Release="0.2.2-rc.5";
 public const string Data="编号,组别,得分\r\n01,A,60\r\n02,B,90\r\n03,A,80\r\n04,B,\r\n05,A,70\r\n06,B,70\r\n";
 public const string TaskText="先只读 成绩.csv，告诉我列名、数据行数和缺失位置，提出处理办法，等我确认。不要写文件、安装软件或访问网络。";
 public const string Follow="按组计算得分均值，空值不计入人数和总分，不能补零。只新建 结果.csv，UTF-8 编码，表头为 组别,有效人数,均分，每组一行，均分写数字。保持原文件不变。在对话中列出算式和排除的编号，不要推断因果。";
 public static bool Supported(string version) {
  Version v; return Version.TryParse(version.Trim().TrimStart('v'),out v) && v>=new Version(24,9,0);
 }
 public static string NewLab(string root) {
  string dir=Path.Combine(root,"练习-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+"-"+Guid.NewGuid().ToString("N").Substring(0,5));
  Directory.CreateDirectory(dir);
  using(var stream=new FileStream(Path.Combine(dir,"成绩.csv"),FileMode.CreateNew,FileAccess.Write))
  using(var w=new StreamWriter(stream,new UTF8Encoding(true))) w.Write(Data);
  return dir;
 }
 public static string Check(string dir) {
  string src=Path.Combine(dir,"成绩.csv"), dst=Path.Combine(dir,"结果.csv");
  if(!File.Exists(src)||new FileInfo(src).Length>4096||File.ReadAllText(src)!=Data)return "原表已被改动或移走。保留现场，新建一份练习再试。";
  if(!File.Exists(dst))return "找不到 结果.csv。确认 DSH 选中当前目录，检查是否误存为 结果.csv.txt。";
  if(new FileInfo(dst).Length>16384)return "结果文件过大，请仅保留表头和两组数据。";
  var lines=File.ReadAllLines(dst,new UTF8Encoding(false,true)).Where(x=>x.Trim()!="").ToArray();
  if(lines.Length!=3)return "应有一行表头、两行数据，不要附加说明或 Markdown。";
  var rows=lines.Select(l=>l.Split(',').Select(s=>s.Trim().Trim('"')).ToArray()).ToArray();
  if(!rows[0].SequenceEqual(new[]{"组别","有效人数","均分"}))return "请检查表头和英文逗号，顺序应为 组别,有效人数,均分。";
  foreach(string group in new[]{"A","B"}) {
   var r=rows.Skip(1).FirstOrDefault(x=>x.Length==3&&x[0]==group);
   if(r==null)return "缺少 "+group+" 组三列数据，请检查组名和分隔符。";
   if(r[1]!=(group=="A"?"3":"2"))return group+" 组有效人数不对。04 号没有分数，空白不能当作零。";
   decimal n;
   if(!decimal.TryParse(r[2],System.Globalization.NumberStyles.AllowDecimalPoint,System.Globalization.CultureInfo.InvariantCulture,out n)||n!=(group=="A"?70:80))return group+" 组均分不对。用该组得分总和除以有效人数，再算一次。";
  }
  return "通过  ·  原表文本未变。A 组 210 ÷ 3 = 70，B 组 160 ÷ 2 = 80。仅凭这 5 个分数，不能说 B 组的教学方法更好。";
 }
}
