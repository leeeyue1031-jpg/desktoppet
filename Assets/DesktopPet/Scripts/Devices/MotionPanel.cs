using UnityEngine;

public partial class DesktopInputActivity {
    public static readonly string[] LibraryNames=("Idle Walk Run Jump Land SitDown SitIdle StandUp LieDown RollOver "+
        "Sleep WakeUp Stretch Yawn GroomFace ScratchHead Think Read TurnPage Eat Drink WatchVideo "+
        "Wave PetReaction PokeReaction PickedUp Dangling Struggle PutDown LandingBounce "+
        "Happy Excited Sad Cry Angry Surprised Shy Sleepy Curious Bored Celebrate Dance").Split();
    static readonly string[] Labels=("待机 散步 跑步 起跳 落地 坐下 坐姿 起身 趴下 打滚 "+
        "睡觉 醒来 伸懒腰 哈欠 洗脸 挠头 思考 阅读 翻页 吃东西 喝水 看视频 "+
        "挥手 抚摸 戳脸 拎起 悬挂 挣扎 放下 回弹 "+
        "开心 兴奋 难过 哭泣 生气 惊讶 害羞 困倦 好奇 无聊 庆祝 跳舞").Split();
    static readonly int[] bounds={0,10,22,30,42};
    static readonly string[] groups={"基础","生活","互动","情绪"};
    int group;
    Texture2D thumbs;
    void LibraryUI(){
        L("动作库  ·  "+action+"  /  "+Mood);
        StartRow();
        for(int i=0;i<groups.Length;i++)if(B(groups[i]))group=i;
        EndRow();
        StartRow();
        if(B(loop?"循环中":"单次"))loop=!loop;
        if(B(autonomous?"自主开":"自主关")){autonomous=!autonomous;manual=false;}
        if(B("耳型")){
            var parts=PetCatalog.Modules[0];var earPart=pet.look.modules[0];
            earPart.id=parts[(System.Array.IndexOf(parts,earPart.id)+1)%parts.Length];pet.Apply();
        }
        EndRow();
        if(!thumbs)thumbs=Resources.Load<Texture2D>("MotionSheet");
        for(int i=bounds[group];i<bounds[group+1];i++){
            int col=(i-bounds[group])%3;
            if(col==0)StartRow();
            GUILayout.BeginVertical(GUILayout.Width(82));
            Rect r=GUILayoutUtility.GetRect(80,70);
            if(thumbs)GUI.DrawTextureWithTexCoords(r,thumbs,new Rect(i%7/7f,1-(i/7+1)/6f,1f/7,1f/6));
            if(GUI.Button(r,GUIContent.none,GUIStyle.none) | B(Labels[i]))Request(LibraryNames[i]);
            GUILayout.EndVertical();
            if(col==2 || i+1==bounds[group+1])EndRow();
        }
    }
}
