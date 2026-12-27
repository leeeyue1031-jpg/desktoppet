using UnityEngine;
[CreateAssetMenu(menuName="DesktopPet/Typing profile")]
public class TypingProfile:ScriptableObject {
 [System.Serializable]public class Values {
  [Header("正交构图 · 角度")]
  [InspectorName("镜头水平偏角"),Range(0,8)]public float yaw;
  [InspectorName("镜头俯视角"),Range(0,10)]public float pitch;
  [InspectorName("脸相对镜头偏转"),Range(0,8)]public float face;
  [InspectorName("抬头补偿比例"),Range(0,1.5f)]public float compensate;
  [InspectorName("正交半高"),Range(1.4f,2.2f)]public float size;
  [InspectorName("取景中心高度"),Range(1,1.55f)]public float center;
  [Header("键盘 · 相对宠物")]
  [InspectorName("字母面倾角"),Range(20,40)]public float tilt;
  [InspectorName("高度"),Range(.28f,.52f)]public float height;
  [InspectorName("前移"),Range(.55f,1)]public float front;
  [InspectorName("横移"),Range(-.22f,.22f)]public float offset;
  [InspectorName("缩放"),Range(.78f,1.14f)]public float scale;
  [InspectorName("键程"),Range(.01f,.055f)]public float depth;
  [Header("双爪 · 毫秒")]
  [InspectorName("抬手"),Range(40,90)]public int lift;
  [InspectorName("下落"),Range(30,60)]public int strike;
  [InspectorName("接触"),Range(20,40)]public int hold;
  [InspectorName("回弹"),Range(60,120)]public int returnMs;
  [InspectorName("抬起高度"),Range(.05f,.32f)]public float rise;
  [InspectorName("回弹幅度"),Range(.02f,.19f)]public float bounce;
  [InspectorName("身体联动"),Range(0,1.5f)]public float body;
  [InspectorName("展开耗时"),Range(.04f,.2f)]public float appear;
  [InspectorName("空闲收起秒数"),Range(1,10)]public float idle;
  public bool privacy,letters,glow,sink,bubble,precise,mini,effects,sound,hide;
  public Values Copy()=>(Values)MemberwiseClone();
 }
 [InspectorName("构图与动作参数")] public Values settings;
 public Shader ink;
 public Material keyMaterial;
 [Tooltip("由左手负责的虚拟键码，其他归右手")]public int[] left;
}
