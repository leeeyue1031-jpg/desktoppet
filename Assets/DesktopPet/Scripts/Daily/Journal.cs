using System;
using UnityEngine;
using System.Linq;
using System.Collections.Generic;
public partial class DesktopInputActivity {
bool calendarOpen,inspectionDaily;
static string PickPhrase(int id,string choices){var list=choices.Split('|');return list[id%list.Length];}
public static string Story(DailyRow r){
 int i=DailyLedger.Date(r.date).DayOfYear;
 var words=new List<string>();
 words.Add(PickPhrase(i,"爪爪手记，开写！|给今天留个脚印。|小猫播报时间到。|摊开我的小本子。|今天这页归我啦！|我把今天装进纸袋。|让我想想今天的事。|日历又薄了一点。|一页新纸，正好。|今天也想写两行。|我来记流水账啦。|日子像一颗小糖。|把这一天夹进书里。|我在页角画了个圈。|先按个小爪印。"));
 if(!string.IsNullOrEmpty(r.festival))words.Add("今天是"+r.festival+"！");
 if(r.keys>0)words.Add(string.Format(PickPhrase(i,"今天键盘响了{0}次。|数了数，一共敲了{0}下。|我们攒下{0}次按键。|小爪子的节拍有{0}拍。|今天的按键记录是{0}次。|哒哒哒，敲了{0}下！|键盘小曲有{0}个音。|我记下了{0}次敲击。|键盘陪我们忙了{0}下。|按键计数停在{0}。|今天敲键盘{0}次呢。|小键帽起落了{0}次。|这一页有{0}声哒哒。|键盘给今天盖了{0}个章。"),r.keys));
 if(r.games>0)words.Add($"玩了{r.games}局，我赢了{r.losses}局，你赢了{r.wins}局。");
 if(r.catches>0)words.Add($"被你抓到{r.catches}次小动作，喵。");
 if(r.touches>0)words.Add($"我们互动了{r.touches}次。");
 if(r.longest>=5)words.Add("最长的一段键盘小曲有"+SpanDaily(r.longest)+"。");
 if(!string.IsNullOrEmpty(r.weather))words.Add("天气小卡上写着"+r.weather+"。");
 if(r.music>=1)words.Add("一起听了"+SpanDaily(r.music)+"音乐。");
 if(r.pen>=1)words.Add("画笔忙了"+SpanDaily(r.pen)+"。");
 if(r.pad>=1)words.Add("手柄动了"+SpanDaily(r.pad)+"。");
 if(r.time>=1)words.Add("我陪了你"+SpanDaily(r.time)+"。");
 words.Add(JournalTail(i));
 return string.Join("",words);
 }
 public static string JournalTail(int i){
 var images="小爪印|一朵纸花|猫咪邮票|星星贴纸|一条小鱼|橘色丝带|奶茶色的云|小小的月亮|一只纸船|格子胶带|一片叶子|金色小铃铛|小蘑菇|蓝色蝴蝶结".Split('|');
 var phrases="想在页角画个{0}。|这页配上{0}就好了。|今天的书签，想选{0}。|把{0}送给明天的我。|这段日子，像不像{0}？|我给这页取名叫「{0}」。|要用{0}当落款吗？|给你留个{0}当纪念。|下次一起画{0}吧。|好想收集{0}呀。|梦里见，记得带上{0}。|把{0}藏进想象的口袋。".Split('|');
 if(i%5!=0){int index=i-i/5;return string.Format(phrases[(index/14)%12],images[index%14]);}
 return PickPhrase(i,"下页见。|合上本子，抱抱。|明天也给我留个位置吧。|想给今天贴颗星。|小爪子收工。|这一页我喜欢。|写到这里刚刚好。|想把今天折成纸飞机。|晚一点再见啦。|给自己一个小小的赞。|期待下一页。|把今天轻轻收好。|今天值得一个句号。|这页就叫小日子吧。|想和你慢慢走。|纸上有我的好心情。");
}
void CalendarDaily(bool food){
 var first=new DateTime(historyDate.Year,historyDate.Month,1);
 if(DB(314,155,100,"上月"))historyDate=first.AddMonths(-1);
 if(DB(801,155,103,"下月"))historyDate=first.AddMonths(1);
 DL(417,155,378,first.ToString("yyyy 年 MM 月"),21);
 for(int i=0;i<7;i++)DL(317+i*85,205,75,"一二三四五六日"[i].ToString());
 for(int i=0;i<DateTime.DaysInMonth(first.Year,first.Month);i++){
 int j=i+((int)first.DayOfWeek+6)%7;var date=first.AddDays(i);var r=diary.Find(DailyLedger.Id(date));
 if(DB(317+j%7*85,244+j/7*48,74,(i+1)+(r?.favorite==true?" ★":""),r!=null&&(!food||r.food!=""))){historyDate=date;if(!food)calendarOpen=false;}
 }
 var day=diary.Find(DailyLedger.Id(historyDate));
 if(food){
 var meals=diary.rows.Where(r=>r.date/100==DailyLedger.Id(first)/100).SelectMany(r=>r.food.Split('|')).Where(s=>s!="").ToArray();
 DL(310,552,608,historyDate.ToString("MM.dd")+"   "+(day?.food??"未记录").Replace("|","  "),17,62);
 DL(310,622,608,"本月 "+meals.Length+" 餐    最常吃 "+meals.GroupBy(s=>s).OrderByDescending(g=>g.Count()).FirstOrDefault()?.Key);
 }else DL(310,563,608,string.Join("   ",diary.rows.Where(r=>r.date/100==DailyLedger.Id(first)/100&&!string.IsNullOrEmpty(r.festival)).Select(r=>r.date%100+"日 "+r.festival)),16,78);
}
void JournalView(){
 if(DB(323,103,120,calendarOpen?"回到手账":"翻日历"))calendarOpen=!calendarOpen;
 if(calendarOpen){CalendarDaily(false);return;}
 if(DB(459,103,90,"前页"))historyDate=historyDate.AddDays(-1);
 DL(552,104,238,historyDate.ToString("yyyy.MM.dd")+"  周"+"日一二三四五六"[(int)historyDate.DayOfWeek],19);
 if(DB(797,103,109,"后页")&&historyDate<local.Date)historyDate=historyDate.AddDays(1);
 var r=diary.Find(DailyLedger.Id(historyDate));
 if(r==null){DL(312,285,590,"这一天还没有留下爪印。");return;}
 for(int i=0;i<9;i++){Dot(313,185+49*i,15,C(0xd2bb97));Card(new Rect(285,181+49*i,30,8),Peach);}
 Card(new Rect(354,171,528,47),Lime);
 DL(357,177,521,"爪爪手记    "+r.weather+"    "+r.stamp,18);
 string story=r==Today||string.IsNullOrEmpty(r.story)?Story(r):r.story;
 DL(350,227,540,story,18,173);
 string info=(string.IsNullOrEmpty(r.fortune)?"":r.fortune.Split('\n')[0])+"   "+r.food.Replace("|","  ")+"  "+r.rewards;
 Card(new Rect(349,411,545,83),C(0xffedbd));DL(359,416,523,info,16,72);
 DL(336,512,100,"贴纸");r.stamp=Field(431,512,169,r.stamp,9);
 if(DB(615,512,128,r.favorite?"已收藏":"收藏",r.favorite))r.favorite=!r.favorite;
 if(DB(759,512,132,"导出图片"))PrintDaily(r.date+" "+story+" "+info+" "+r.note);
 DL(330,576,100,"我的话");r.note=Field(428,576,464,r.note,80);
 if(DB(528,627,160,"保存手账",true)){SaveDaily();Tell("已收好");}
}
string ExportPath(string file){
 string dir=System.IO.Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.MyDocuments),"DesktopPet");
 System.IO.Directory.CreateDirectory(dir);return System.IO.Path.Combine(dir,(dailyPreview?"preview-":"")+DateTime.Now.ToString("yyyyMMdd-HHmmss-")+file);
}
void PrintDaily(string text){
 var root=new GameObject("Postcard");var cam=root.AddComponent<Camera>();cam.enabled=false;cam.orthographic=true;cam.orthographicSize=2.6f;
 cam.backgroundColor=Milk;cam.clearFlags=CameraClearFlags.SolidColor;cam.cullingMask=1<<30;
 cam.transform.position=new Vector3(-1.65f,1,8);cam.transform.rotation=Quaternion.Euler(0,180,0);
 var parts=pet.GetComponentsInChildren<Renderer>().Select(r=>r.gameObject).Distinct().ToDictionary(o=>o,o=>o.layer);
 var target=RenderTexture.GetTemporary(1400,960,24);var prev=RenderTexture.active;
 var tex=new Texture2D(1400,960,TextureFormat.RGB24,false);
 try{
 foreach(var go in parts.Keys)go.layer=30;
 var label=new GameObject("Print");label.layer=30;label.transform.SetParent(root.transform,false);label.transform.localPosition=new Vector3(1.36f,0,4);
 var tm=label.AddComponent<TextMesh>();tm.font=gameFont;tm.GetComponent<MeshRenderer>().sharedMaterial=gameFont.material;
 tm.fontSize=34;tm.characterSize=.041f;tm.anchor=TextAnchor.MiddleCenter;tm.alignment=TextAlignment.Center;tm.color=InkMini;
 var lines=new System.Text.StringBuilder("爪 印 日 常\n\n");int k=0;
 foreach(char ch in text.Replace("\n"," ")){lines.Append(ch);if(++k==22){lines.AppendLine();k=0;}}
 tm.text=lines.ToString();
 var bounds=tm.GetComponent<MeshRenderer>().bounds.size;
 tm.characterSize*=Mathf.Min(1,3.98f/Mathf.Max(.01f,bounds.x),4.56f/Mathf.Max(.01f,bounds.y));
 cam.targetTexture=target;cam.Render();RenderTexture.active=target;tex.ReadPixels(new Rect(0,0,1400,960),0,0);tex.Apply();
 System.IO.File.WriteAllBytes(dailyPreview&&inspectionDaily?"Logs/DailyCard.png":ExportPath("card.png"),tex.EncodeToPNG());Tell("图片已存至文档 / DesktopPet");
 }finally{foreach(var e in parts)e.Key.layer=e.Value;cam.targetTexture=null;RenderTexture.active=prev;RenderTexture.ReleaseTemporary(target);Destroy(tex);Destroy(root);}
}
}
