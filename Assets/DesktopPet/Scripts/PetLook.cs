using System;
using System.Linq;
using UnityEngine;

[Serializable]
public class PartLook {
    public string id, tint="FFFFFF";
    [Range(-1,1)] public float x,y,z,size,angle;
    public PartLook(string id,string tint="FFFFFF"){this.id=id;this.tint=tint;}
}

[Serializable]
public class PetLook {
    public int version=2;
    public float[] shape=new float[17];
    public string face="Round", body="Standard", coat="cream";
    public string baseColor="FDE8CD", secondary="FFF3E1", marking="9D7659";
    public PartLook[] modules={new PartLook("dog"),new PartLook("curl"),new PartLook("curl")};
    public PartLook[] features={new PartLook("oval","573C30"),new PartLook("none","573C30"),new PartLook("cat","573C30"),new PartLook("double","654635"),new PartLook("oval","F2B8AC")};
    public string[] accessories={"star","none","none","none","none","none"};
    // Older v2 saves omit these fields. A missing array means centered accessories.
    public Vector2[] accessoryOffsets;
    public string[] accessoryColors;
    public string DecorationColor(int slot) => accessoryColors?.Length == accessories.Length &&
        !string.IsNullOrEmpty(accessoryColors[slot]) ? accessoryColors[slot] : null;
    public void TintDecoration(int slot,string hex)
    {
        if (accessoryColors?.Length != accessories.Length) accessoryColors = new string[accessories.Length];
        accessoryColors[slot] = hex;
    }
    // Secondary hat trim, petals, collar charm and pack flap keep their original materials until edited.
    public string[] accessoryTrim;
    public string Trim(int slot) => accessoryTrim?.Length==6 && !string.IsNullOrEmpty(accessoryTrim[slot]) ? accessoryTrim[slot] : null;
    public void SetTrim(int slot,string hex){
        if(accessoryTrim?.Length!=6) accessoryTrim=new string[6];
        accessoryTrim[slot]=hex;
    }
    public static int PaintRegion(string name) => name.EndsWith("_wreath_Honey") ? -1 :
        name.EndsWith("_ribbon") || name.EndsWith("_wreath_Ivory") || name.EndsWith("_charm") || name.EndsWith("_flap") ? 1 : 0;
    public float badgeSize, badgeAngle;
    public bool customSecondary, customMarking;

    public Vector2 Offset(int slot) => accessoryOffsets == null || accessoryOffsets.Length == 0 ? Vector2.zero : accessoryOffsets[slot];

    public void Place(int slot, Vector2 position)
    {
        if (accessoryOffsets == null || accessoryOffsets.Length == 0) accessoryOffsets = new Vector2[PetCatalog.Slots.Length];
        accessoryOffsets[slot] = new Vector2(Mathf.Clamp(position.x,-1,1),Mathf.Clamp(position.y,-1,1));
    }

    public void SetCoatColor(int channel, string hex)
    {
        switch (channel)
        {
            case 0: baseColor = hex; break;
            case 1: secondary = hex; customSecondary = true; break;
            case 2: marking = hex; customMarking = true; break;
            default: throw new ArgumentOutOfRangeException(nameof(channel));
        }
    }

    public float Weight(int i){
        int first=i<10?0:10, end=i<10?10:17;
        float total=0;
        for(int k=first;k<end;k++)total+=Mathf.Abs(shape[k]);
        return shape[i]*Mathf.Min(1f,2.5f/Mathf.Max(.001f,total));
    }
    public bool Valid(){
        if(version!=2 || shape?.Length!=17 || modules?.Length!=3 || features?.Length!=5 || accessories?.Length!=6)return false;
        if (accessoryTrim != null && accessoryTrim.Length!=0 && (accessoryTrim.Length!=6 ||
            !accessoryTrim.All(c=>string.IsNullOrEmpty(c)||PetCatalog.ValidColor(c)))) return false;
        if (accessoryColors != null && accessoryColors.Length != 0 &&
            (accessoryColors.Length != accessories.Length || !accessoryColors.All(c=>string.IsNullOrEmpty(c)||PetCatalog.ValidColor(c)))) return false;
        if (!(Mathf.Abs(badgeAngle) <= 1 && Mathf.Abs(badgeSize) <= 1)) return false;
        if (accessoryOffsets != null && accessoryOffsets.Length != 0 && (accessoryOffsets.Length != accessories.Length ||
            !accessoryOffsets.All(p => Mathf.Abs(p.x) <= 1 && Mathf.Abs(p.y) <= 1))) return false;
        if(!PetCatalog.Coats.Contains(coat) || !shape.All(v=>!float.IsNaN(v)&&Mathf.Abs(v)<=1))return false;
        if(!new[]{baseColor,secondary,marking}.All(PetCatalog.ValidColor))return false;
        for(int i=0;i<3;i++)if(!PetCatalog.ValidPart(modules[i],PetCatalog.Modules[i]))return false;
        for(int i=0;i<5;i++)if(!PetCatalog.ValidPart(features[i],PetCatalog.Features[i]))return false;
        for(int i=0;i<6;i++)if(!PetCatalog.Accessories[i].Contains(accessories[i]))return false;
        return true;
    }
}
public static class PetCatalog {
    public static readonly string[] Shapes="HeadWidth HeadHeight HeadDepth Dome Forehead CheekWidth CheekVolume ChinWidth ChinLength HeadRatio BodyWidth BodyDepth BodyHeight Belly ArmLength ArmGirth FootSize".Split();
    public static readonly string[] ShapeLabels="头部宽度 头部高度 头部厚度 头顶圆润 额头高度 脸颊宽度 脸颊饱满 下巴宽度 下巴长度 头身比例 身体宽度 身体厚度 身体高度 腹部饱满 手臂长度 手臂粗细 脚部大小".Split();
    public static readonly string[] Faces="Round Puffy Tapered Oval Flat SoftSquare".Split();
    public static readonly string[] Bodies="Slim Standard RoundBody Chubby Stocky Tall".Split();
    public static readonly string[][] Modules={"dog cat rabbit panda none".Split(),"curl cat dog ball short none".Split(),"curl single double triple leaf none".Split()};
    public static readonly string[][] Features={"oval round dot vertical droop squint deadpan closed smile cry surprise excited angry dizzy".Split(),"none single double curl flare triple lower".Split(),"cat grin tongue pout pucker surprise deadpan yawn smile smirk tinyHeart kitten nervous fang tinyO bunny".Split(),"none single double triple thick long droop dots".Split(),"none round oval slash heart spiral cloud".Split()};
    public static readonly string[] Slots="chest neck face hat clip back".Split();
    public static readonly string[][] Accessories={"none star heart paw flower moon bolt clover bow diamond butterfly apple cherry cloud sun mushroom".Split(),"none bow scarf bell".Split(),"none glasses".Split(),"none witch crown wreath".Split(),"none barrette".Split(),"none pack wings".Split()};
    // First two rows of the Creator/Icons atlas are also the body decal masks.
    public static readonly string[] BadgeColors = "B7A27B F7B531 F27180 956141 EC9488 8575BE F5A925 63AC87 EA7999 589CC8 A784D5 E65F52 D95162 75BCE3 F8A623 DF765B".Split();
    public static readonly string[] Coats="white black cream bluegrey gingerwhite cow tuxedo silverTabby orangeTabby brownTabby calico tortie siamese ragdollBicolor ragdollMitted shiba corgi beagle collie husky dalmatian panda redPanda dutch himalayan lop".Split();
    static readonly string[] palettes={
        "FFF7EA E8D7C7 987B68","5C5353 6B625F 2D2B2A","FDE8CD FFF3E1 9D7659","A9AFB7 D2D9DB 65707C",
        "FFF0D9 E8A063 975F43","FFF8EB 4B4441 363332","423C39 FFF5E6 B0A396","B7B3B0 F3E7D9 716D6E",
        "E9AC73 FFF0D8 B57448","BC9879 F3E3CF 715345","FFF3E2 D89357 564542","604A40 B97F52 362F2C",
        "EBD6BE DAC0A8 785C50","FFF0DF D7BCA7 9E8171","E4D3C6 FFF6E9 79665E","D69358 FFEEDA 895D48",
        "DD9B5F FFF3E0 A46C45","CF956A FFF0DC 5A4841","494342 FFF5E8 7B6958","A4ACAE FFF5EA 5A6168",
        "FFF7EA E3D7C8 443C39","FFF4DE EEDAC7 443C3A","C3774E FFF0D6 674A40","9C857B FFF4E7 725F59",
        "F7EEE3 E3D5C7 786766","EED2AD FFF0D9 BD967C"};
    public static void Coat(PetLook l,int i){
        l.customSecondary = l.customMarking = false;
        l.coat=Coats[i];var p=palettes[i].Split();l.baseColor=p[0];l.secondary=p[1];l.marking=p[2];
    }
    public static bool ValidColor(string s)=>s!=null && s.Length==6 && ColorUtility.TryParseHtmlString("#"+s,out _);
    public static bool ValidPart(PartLook p,string[] ids)=>p!=null && ids.Contains(p.id) && ValidColor(p.tint) && new[]{p.x,p.y,p.z,p.size,p.angle}.All(n=>!float.IsNaN(n)&&Mathf.Abs(n)<=1);
    public static Color ColorOf(string html){ColorUtility.TryParseHtmlString("#"+html,out var c);return c;}
    public static void Preset(PetLook l,bool face,int i){
        var v=l.shape;
        if(face){
            Array.Clear(v,0,10);l.face=Faces[i];
            switch(i){case 0:break;case 1:v[5]=.9f;v[6]=1;break;case 2:v[7]=-.95f;v[5]=-.5f;v[8]=.55f;break;case 3:v[1]=.85f;v[0]=-.45f;break;case 4:v[1]=-.9f;v[0]=.83f;break;case 5:v[7]=.9f;v[5]=.22f;v[4]=-.42f;break;}
        }else{
            Array.Clear(v,10,7);l.body=Bodies[i];
            switch(i){case 0:v[10]=-.8f;v[11]=-.55f;break;case 2:v[13]=.7f;v[10]=.4f;break;case 3:v[13]=1;v[10]=.95f;v[11]=.75f;break;case 4:v[12]=-.9f;v[10]=.85f;v[13]=.75f;break;case 5:v[12]=1;v[10]=-.65f;v[14]=.5f;break;}
        }
    }
}
