using System;
using UnityEngine;
using System.Linq;
using System.Collections.Generic;
public partial class DesktopInputActivity {
public int[] fortuneWeights={3,12,20,25,20,12,7,1};
static readonly string[] ranks="超级大吉 大吉 中吉 小吉 吉 末吉 凶 大凶".Split(),themesDaily="综合 学业 工作 感情 财运 游戏".Split();
static readonly string[] linesDaily={
"把窗开一道缝，让风先走一步|试试换个座位看风景|今天给日程留一格空白|小路尽头也有好看的花|收拾抽屉，给惊喜腾个窝|把愿望折成小船|别跟着钟摆着急|绕开的水坑也能照见天|旧照片里藏着新点子|给自己写张明信片|慢慢喝完第一杯茶|今天适合穿最喜欢的颜色|雨声可以替你数拍子|休息也值得打个勾|把小烦恼晾在阳台上|种子不必向春天交作业|一条散步路线也能是旅行|给明天留颗糖",
"先把题目念给小猫听|把大章节切成小饼干|错题是回程路标|先认领一个新单词|课本边缘适合画地图|给难点起个外号|合上书试着讲一遍|卡住时先换支笔|从最短的证明开始|用颜色串起散落的知识|让好奇心领一次路|背包轻一点，问题带一个|页码每天走一步也好|下课后追一追那个为什么|先搭框架再添砖瓦|练习册也要放课间假|笔记不必长得一模一样|今天给理解多一点时间",
"先把最小的任务送回家|给邮件留一次回读|会议前写下最想问的事|桌面空一角，思路宽一点|把截止日画进日历|给搭档一次具体的感谢|草稿可以先不漂亮|难题值得两个人看|把需求说成一句话|列清今天不做的事|给文件取个明白的名字|灵感来时先画个圈|给午休留一把椅子|进度条也有安静的时候|完成比反复开头珍贵|让清单短到一眼看完|把经验装进小纸条|下班前替明天铺条路",
"记得对想念的人问好|把喜欢说具体一点|听完一句再递出下一句|邀请朋友去看晚霞|给沉默留一张软垫|相处也需要透透气|分享一首喜欢的歌名|道谢不用等到节日|先问对方需要什么|想念可以短到一句早安|约一次不赶时间的饭|不同步也能并肩走|把夸奖当面送出去|小误会适合慢慢拆|给久别的朋友寄一朵云|照顾自己也是温柔|回复不必写成满分作文|承诺从小事开始",
"给零钱找个固定住处|购物车可以过一夜|先看看家里还有什么|旧杯子也能装新茶|把心愿和需要分两列|给快乐留一点预算|给闲置物找新用途|带水杯出门也很酷|比价记得算上运费|让账单在阳光下排好队|借来的书也有香味|先修一修旧拉链|免费的晚霞值得收藏|优惠券不用张张毕业|分享比囤积轻快|给纪念品留个小格子|钱包也想放一天假|让小目标装得进口袋",
"开局先和队友打招呼|试一次没走过的路线|停下来看看地图的边角|失败回放里找一个细节|给新手留一盏灯|休息区也有彩蛋|熟悉的角色换个搭配|准备好再点下一局|别忘了存档点|赢了记得夸夸队友|输赢之外还有好风景|把连招拆成三个小节|先读一遍道具说明|给手腕放个短假|合作时说清下一步|收集一段有趣的旅程|练习场也值得欢呼|最后一局说到做到"};
int topic,archive;bool browsing;float shake,drawAt=-10;
public static int RankAt(int[] weights,int roll){for(int i=0;i<weights.Length;i++){roll-=Math.Max(0,weights[i]);if(roll<0)return i;}return 4;}
public void DrawFortune(int forced=-1){
 if(!string.IsNullOrEmpty(Today.fortune)&&(!dailyPreview||forced<0))return;
 int rank=dailyPreview&&forced>=0?forced:RankAt(fortuneWeights,dice.Next(Math.Max(1,fortuneWeights.Sum(x=>Math.Max(0,x)))));
 int n=dice.Next(18),id=topic*18+n+1;
 string Pick(string s){var list=s.Split();return list[dice.Next(list.Length)];}
 string special=diary.rows.Count(r=>!string.IsNullOrEmpty(r.fortune))==99?"百签纪念":dice.Next(8)==0?Pick("小鱼干彩蛋 爱心空白签 宠物心愿 偷塞好运 竹签撒落 金色签面"):"";
 Today.fortune=$"第 {id:000} 签   ·   {ranks[rank]}   /   {themesDaily[topic]}   {special}\n\n{linesDaily[topic].Split('|')[n]}\n\n{Pick("不必一下做完，先试一小步。 今天的节奏可以自己决定。 给改变留一点耐心。 把注意力放回眼前。")}\n\n幸运色  {Pick("薄荷绿 蜜桃粉 海盐蓝 奶油黄")}     数字  {dice.Next(10)}     食物  {Pick("草莓 蛋糕 云吞 寿司 豆花")}\n\n宜  {Pick("散步 整理 听歌 写日记")}     忌  {Pick("逞强 拖延 急躁 熬夜")}\n\n{(rank>=6?"不怕，今天我替你挡住小乌云！":"好运分你一半，另一半藏在爪爪里。")}";
 SaveDaily();shake=0;drawAt=gameTime;Sound(2);pet.Expression(null,rank<6?"grin":"pout",2,true);
}
void FortuneView(){
 var list=diary.rows.Where(r=>!string.IsNullOrEmpty(r.fortune)).Reverse().ToArray();
 if(DB(759,105,155,browsing?"返回今日":"签文图鉴 "+list.Length)){browsing=!browsing;archive=0;}
 var row=browsing&&list.Length>0?list[archive]:Today;
 DL(314,105,405,$"{row.date}   /   每日一签  ·  仅供娱乐",18);
 if(string.IsNullOrEmpty(row.fortune)){
 for(int i=0;i<6;i++)if(DB(336+i%3*190,224+i/3*68,176,themesDaily[i],topic==i,54))topic=i;
 DL(310,408,605,"按住左边的签筒左右摇晃，或直接抽签",20);
 if(Event.current.type==EventType.MouseDrag&&uiMouse.x<285){shake+=Math.Abs(Event.current.delta.x);if(shake>330)DrawFortune();}
 Card(new Rect(396,477,430*Mathf.Clamp01(shake/330),9),Peach);
 if(DB(490,536,246,"抽一根签",true,60))DrawFortune();
 }else{
 Soft(new Rect(329,165,568,420),C(0xffedbd));Dot(611,184,16,Peach);
 if(gameTime-drawAt<1.2f){if(DB(502,340,220,"跳过动画"))drawAt=-10;return;}
 DL(342,195,542,row.fortune,19,371);
 if(DB(332,612,116,"上一签")&&archive+1<list.Length){archive++;browsing=true;}
 if(DB(471,612,116,row.lucky?"已收藏":"收藏",row.lucky)){row.lucky=!row.lucky;SaveDaily();}
 if(DB(611,612,116,"导出"))PrintDaily(row.date+" "+row.fortune);
 if(DB(751,612,116,"下一签")&&archive>0)archive--;
 }
}
}
