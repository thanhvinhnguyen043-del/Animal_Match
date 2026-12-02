using UnityEngine;
using UnityEngine.UI;

public class RoundedImage : Image
{
    [Min(0)] public float cornerRadius=24;
    public override Texture mainTexture => Texture2D.whiteTexture;
    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        var rect=GetPixelAdjustedRect();
        float radius=Mathf.Clamp(cornerRadius,0,Mathf.Min(rect.width,rect.height)/2);
        mesh.Clear();
        mesh.AddVert(rect.center,color,new Vector2(.5f,.5f));
        int outer=0;
        for(int corner=0;corner<4;corner++)
        {
            var center = new Vector2(
                corner == 0 || corner == 3 ? rect.xMax-radius : rect.xMin+radius,
                corner < 2 ? rect.yMax-radius : rect.yMin+radius);
            for(int segment=0;segment<=8;segment++)
            {
                float angle=(corner*90+segment*90f/8)*Mathf.Deg2Rad;
                var point=center+new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*radius;
                mesh.AddVert(point,color,Vector2.zero);
                outer++;
            }
        }
        for(int index=0;index<outer;index++) mesh.AddTriangle(0,index+1,(index+1)%outer+1);
    }
}
