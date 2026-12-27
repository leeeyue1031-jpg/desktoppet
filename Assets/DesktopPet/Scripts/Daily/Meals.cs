using System;
using UnityEngine;
using System.Linq;
using System.Collections.Generic;
public partial class DesktopInputActivity {
static readonly string[] menuBase={
"早餐 清淡 自己做|白粥 小米粥 南瓜粥 红豆粥 玉米粥 鸡蛋羹 水煮蛋 全麦吐司 牛奶燕麦 蒸红薯 紫薯 蒸玉米",
"早餐 中餐 小吃 出去吃|油条 豆浆 豆腐脑 鸡蛋灌饼 肉包 菜包 煎饼果子 手抓饼 饭团 烧麦 生煎 锅贴",
"午餐 中餐 食堂|红烧肉 糖醋排骨 木须肉 鱼香肉丝 回锅肉 宫保鸡丁 土豆炖牛肉 咖喱鸡饭 卤鸡腿饭 青椒肉丝 排骨饭 番茄炒蛋",
"晚餐 家常菜 自己做 清淡|清蒸鱼 蒸排骨 丝瓜炒蛋 清炒时蔬 冬瓜汤 白灼虾 鲫鱼汤 香菇菜心 玉米排骨汤 虾仁蒸蛋 白菜炖豆腐 西芹百合",
"午餐 晚餐 粉面 外卖|牛肉面 鸡丝面 炸酱面 热干面 阳春面 葱油拌面 过桥米线 肠粉 桂林米粉 刀削面 牛肉粉 肉酱面",
"午餐 西餐 出去吃|牛排 意面 披萨 海鲜焗饭 奶油蘑菇汤 金枪鱼沙拉 墨西哥卷 羊排 法式焗蜗牛 烤鸡排 烩饭 芝士通心粉",
"午餐 晚餐 日韩料理 出去吃|寿司 豚骨拉面 鳗鱼饭 石锅拌饭 泡菜汤 韩式炸鸡 冷面 天妇罗 乌冬面 亲子饭 紫菜包饭 味噌汤",
"夜宵 小吃 外卖|烤冷面 臭豆腐 炸串 关东煮 卤味 盐酥鸡 肉夹馍 鸭血粉丝汤 章鱼小丸子 炒河粉 蚵仔煎 蛋炒饭",
"午餐 快餐 外卖|汉堡 薯条 炸鸡卷 鸡块 三明治 烤肉饭 黄焖鸡 沙县拌面 卤肉饭 猪排饭 烤鸭饭 双拼饭",
"晚餐 火锅 出去吃|番茄锅 菌汤锅 牛油火锅 椰子鸡 潮汕牛肉锅 涮羊肉 猪肚鸡 部队锅 羊蝎子 酸汤鱼锅 寿喜锅 串串香",
"夜宵 烧烤 出去吃|烤羊肉串 烤茄子 烤鱿鱼 烤鸡翅 烤香菇 烤玉米 烤生蚝 烤面筋 烤五花肉 烤土豆 烤豆皮 烤韭菜",
"下午茶 甜品 甜味|提拉米苏 草莓蛋糕 芒果班戟 豆花 芋圆 双皮奶 红豆沙 布丁 甜甜圈 冰淇淋 泡芙 杨枝甘露",
"下午茶 饮品|美式 拿铁 柠檬茶 茉莉茶 乌龙茶 热可可 抹茶牛奶 奶茶 西瓜汁 橙汁 气泡水 酸奶",
"下午茶 水果 清淡|苹果 香蕉 桃子 橙子 葡萄 蓝莓 西瓜 芒果 火龙果 车厘子 梨 柚子",
"晚餐 中餐 辣味 外卖|水煮鱼 辣子鸡 麻辣香锅 麻婆豆腐 剁椒鱼头 干锅花菜 辣椒炒肉 毛血旺 小炒黄牛肉 麻辣烫 酸菜鱼 口水鸡",
"午餐 食堂 清淡|清汤馄饨 鸡蛋面 紫菜蛋花汤 山药排骨 黑米饭 西兰花炒虾仁 清蒸鸡 南瓜饭 蔬菜汤 鸡胸沙拉 杂粮饭 菌菇汤",
"晚餐 夜宵 粉面 辣味|螺蛳粉 重庆小面 酸辣粉 担担面 麻辣米线 油泼面 肥肠粉 豌杂面 酸汤面 燃面 麻辣拌面 红油抄手"};
public static void SeedMeals(DailyLedger l){
 l.seeded=true;foreach(var line in menuBase){var p=line.Split('|');foreach(var n in p[1].Split())l.dishes.Add(new Dish{name=n,tags=p[0]+" 估算",price=5+3*n.Length});}
}
int mealMode,avoidDays,indexMeal;string include="",exclude="",low="0",high="999",options="",dishName="",tags="",cost="15";
bool stars,onlyCustom,manage,foodLog;
Dish result,editingFood;float serve=-5;
public static bool Fits(Dish f,string include,string exclude,int min,int max)=>!f.ban&&f.price>=min&&f.price<=max&&include.Split().All(t=>(f.name+" "+f.tags).Contains(t))&&!exclude.Split(' ','，',',').Any(t=>t!=""&&(f.name+" "+f.tags).Contains(t));
void MealView(){
 DL(312,103,260,"今天吃什么？",24);
 if(DB(602,103,142,"菜单管理",manage)){manage=!manage;foodLog=false;}
 if(DB(760,103,142,"饮食日历",foodLog)){foodLog=!foodLog;manage=false;}
 if(foodLog){CalendarDaily(true);return;}
 if(manage){
 DL(319,155,570,"名称                 店铺 / 分类 / 食材标签               价格");
 dishName=Field(319,198,166,dishName);tags=Field(498,198,289,tags,64);cost=Field(795,198,100,cost,5);
 if(DB(332,245,203,editingFood==null?"新增":"保存修改",true)&&dishName.Trim()!=""&&int.TryParse(cost,out int price)&&price>=0){
 var f=editingFood??new Dish{custom=true};if(editingFood==null)diary.dishes.Add(f);
 f.name=dishName.Trim().Replace("|","");f.tags=tags;f.price=price;editingFood=null;dishName="";SaveDaily();result=null;}
 if(DB(554,245,140,"取消编辑")){editingFood=null;dishName="";}
 if(DB(713,245,80,"上页"))indexMeal=Math.Max(0,indexMeal-6);
 if(DB(809,245,80,"下页")&&indexMeal+6<diary.dishes.Count)indexMeal+=6;
 for(int i=0;i<6&&indexMeal+i<diary.dishes.Count;i++){
 var f=diary.dishes[indexMeal+i];int y=305+60*i;
 if(DB(315,y,209,f.name)){editingFood=f;dishName=f.name;tags=f.tags;cost=f.price.ToString();}
 if(DB(534,y,100,"收藏",f.star))f.star=!f.star;
 if(DB(647,y,121,"不喜欢",f.ban))f.ban=!f.ban;
 if(DB(782,y,105,"删除")){diary.dishes.Remove(f);editingFood=result=null;SaveDaily();break;}
 }return;}
 for(int i=0;i<3;i++)if(DB(320+i*197,161,186,new[]{"小锅料理","幸运转盘","纸团抓阄"}[i],i==mealMode))mealMode=i;
 DL(314,215,137,"标签 · 空格分隔",15);include=Field(459,215,215,include);
 DL(676,215,70,"预算");low=Field(747,215,65,low,5);high=Field(823,215,65,high,5);
 DL(313,262,135,"排除词");exclude=Field(459,262,183,exclude);
 if(DB(660,262,228,avoidDays==0?"不限近期":"排除近 "+avoidDays+" 天"))avoidDays=avoidDays==0?3:avoidDays==3?7:0;
 if(DB(320,307,124,"仅收藏",stars))stars=!stars;if(DB(458,307,135,"仅自建菜单",onlyCustom))onlyCustom=!onlyCustom;
 DL(605,307,293,"例：午餐 食堂 清淡   /   夜宵",15);
 DL(316,355,249,"通用选择 · 空格分隔，优先");options=Field(569,355,319,options,90);
 int.TryParse(low,out int min);int.TryParse(high,out int max);
 bool general=!string.IsNullOrWhiteSpace(options);
 var pool=general?options.Split().Where(t=>t!="").Select(t=>new Dish{name=t}).ToList():diary.dishes.Where(f=>Fits(f,include,exclude,min,max)&&(!stars||f.star)&&(!onlyCustom||f.custom)&&(avoidDays==0||!diary.rows.Any(r=>r.date>=DailyLedger.Id(local.AddDays(-avoidDays))&&r.food.Split('|').Contains(f.name)))).ToList();
 if(result!=null&&!(general?pool.Any(f=>f.name==result.name)&&result.tags==null:pool.Contains(result)))result=null;
 if(DB(322,410,566,(result==null?"帮我选":"换一个")+"   ·   "+pool.Count+" 个候选",true,46)){
 if(pool.Count>1&&result!=null)pool.RemoveAll(f=>f.name==result.name);if(pool.Count>0){result=pool[dice.Next(pool.Count)];serve=gameTime;Sound(5);}else Tell("没有符合条件的选项");}
 if(result!=null){
 if(gameTime-serve<1)DL(324,491,564,pool[(int)(gameTime*15)%pool.Count].name,24);
 else{
 DL(322,475,565,general?result.name:$"试试 {result.name}  ·  {result.price} 元  /  {result.tags}",18,56);
 if(!general){
 if(DB(319,548,130,diary.chosen==result.name?"已选定":"就吃这个",diary.chosen==result.name)){diary.chosen=result.name;SaveDaily();Tell("选定了，吃完再记账");}
 if(DB(463,548,126,"收藏",result.star))result.star=!result.star;
 if(DB(605,548,128,"不喜欢"))result.ban=true;
 if(DB(748,548,143,"已经吃了",true)){diary.chosen="";Today.food+=result.name+"|";result=null;SaveDaily();Tell("已写进手账");}
 }}}
 DL(316,615,595,"预置价格为估算。标签不能保证商家食材和过敏原安全。",15);
}
}
