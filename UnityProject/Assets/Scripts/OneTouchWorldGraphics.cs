using UnityEngine;

/// <summary>
/// Adds Quest-friendly stadium presentation around the existing match: roof trusses,
/// floodlights, advertising boards, crowd seating and exterior dressing. Geometry is
/// combined into a small number of meshes to avoid thousands of GameObjects.
/// </summary>
public class OneTouchWorldGraphics : MonoBehaviour
{
    public int crowdRows = 5;
    public int crowdSeatsPerStand = 110;
    public bool addFloodlights = true;
    Material dark, trim, seat, board, turfAccent, lamp;
    static readonly Color[] CrowdColours = {
        new Color(0.72f,0.12f,0.12f), new Color(0.10f,0.25f,0.58f),
        new Color(0.82f,0.82f,0.76f), new Color(0.12f,0.15f,0.19f)
    };

    void Start()
    {
        dark = Make(new Color(0.025f,0.035f,0.055f), .35f);
        trim = Make(new Color(0.12f,0.16f,0.21f), .55f);
        seat = Make(new Color(0.16f,0.20f,0.25f), .18f);
        board = Make(new Color(0.025f,0.055f,0.075f), .15f);
        turfAccent = Make(new Color(0.12f,0.34f,0.16f), .02f);
        lamp = Make(new Color(0.88f,0.94f,1f), .05f, true);
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(.43f,.46f,.52f);
        RenderSettings.ambientIntensity = .8f;
        BuildStands();
        BuildAdvertising();
        BuildRoofAndLighting();
        BuildPitchDressing();
        BuildExterior();
    }

    Material Make(Color c, float metallic, bool emission=false)
    {
        Shader s = Shader.Find("Universal Render Pipeline/Lit");
        if (s == null) s = Shader.Find("Standard");
        var m = new Material(s);
        m.color = c;
        if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", metallic);
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", .32f);
        if (emission && m.HasProperty("_EmissionColor"))
        {
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", c * 2.2f);
        }
        return m;
    }

    void BuildStands()
    {
        for (int side=-1; side<=1; side+=2)
        {
            BuildStand(side < 0 ? "West" : "East", new Vector3(side*40f,0,0), true);
        }
        for (int end=-1; end<=1; end+=2)
            BuildStand(end < 0 ? "North" : "South", new Vector3(0,0,end*58f), false);
    }

    void BuildStand(string label, Vector3 centre, bool longSide)
    {
        float width = longSide ? 11f : 82f;
        float length = longSide ? 112f : 11f;
        Cube(label+" Stand Shell", centre+Vector3.up*4.1f, new Vector3(width,8.2f,length), dark);
        for (int tier=0;tier<5;tier++)
        {
            float rise = 1.15f + tier*1.22f;
            float outward = tier*1.05f;
            Vector3 p = centre + Vector3.up*rise;
            p += longSide ? new Vector3(Mathf.Sign(centre.x)*(-2.6f-outward),0,0)
                          : new Vector3(0,0,Mathf.Sign(centre.z)*(-2.6f-outward));
            Vector3 scale = longSide ? new Vector3(1.15f,.42f,length-4f)
                                     : new Vector3(width-4f,.42f,1.15f);
            Cube(label+" Tier "+tier,p,scale,trim);
        }
        CreateCrowdMesh(label, centre, longSide, width, length);
        // Front fascia and stair/raker details.
        Vector3 fascia = centre + Vector3.up*1.05f;
        fascia += longSide ? new Vector3(-Mathf.Sign(centre.x)*5.4f,0,0)
                           : new Vector3(0,0,-Mathf.Sign(centre.z)*5.4f);
        Cube(label+" Stand Fascia",fascia,longSide?new Vector3(.35f,1f,length):new Vector3(width,1f,.35f),board);
    }

    void CreateCrowdMesh(string label, Vector3 centre, bool longSide, float width, float length)
    {
        int count = Mathf.Clamp(crowdSeatsPerStand,20,160);
        int rows = Mathf.Clamp(crowdRows,2,6);
        var vertices = new System.Collections.Generic.List<Vector3>();
        var triangles = new System.Collections.Generic.List<int>();
        for(int row=0;row<rows;row++)
        {
            for(int i=0;i<count;i++)
            {
                float along = ((i+.5f)/count-.5f)*(length-5f);
                float rise = 1.75f + row*1.12f;
                Vector3 pos = centre + Vector3.up*rise;
                if(longSide) pos += new Vector3(-Mathf.Sign(centre.x)*(2.0f+row*.95f),0,along);
                else pos += new Vector3(along,0,-Mathf.Sign(centre.z)*(2.0f+row*.95f));
                AddBox(vertices,triangles,pos,new Vector3(.22f,.42f,.20f),Quaternion.identity);
            }
        }
        var mesh = new Mesh();
        mesh.name = label+" Combined Crowd Mesh";
        mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        mesh.SetVertices(vertices);
        mesh.SetTriangles(triangles,0);
        mesh.RecalculateNormals();
        var go = new GameObject(label+" Crowd");
        go.transform.SetParent(transform,false);
        var mf=go.AddComponent<MeshFilter>(); mf.sharedMesh=mesh;
        var mr=go.AddComponent<MeshRenderer>(); mr.sharedMaterial=seat;
    }

    void AddBox(System.Collections.Generic.List<Vector3> v,System.Collections.Generic.List<int> t,Vector3 p,Vector3 s,Quaternion q)
    {
        int start=v.Count;
        Vector3 h=s*.5f;
        Vector3[] c={new Vector3(-h.x,-h.y,-h.z),new Vector3(h.x,-h.y,-h.z),new Vector3(h.x,h.y,-h.z),new Vector3(-h.x,h.y,-h.z),
                     new Vector3(-h.x,-h.y,h.z),new Vector3(h.x,-h.y,h.z),new Vector3(h.x,h.y,h.z),new Vector3(-h.x,h.y,h.z)};
        foreach(var x in c) v.Add(p+q*x);
        int[] ix={0,2,1,0,3,2,4,5,6,4,6,7,0,1,5,0,5,4,2,3,7,2,7,6,0,4,7,0,7,3,1,2,6,1,6,5};
        foreach(int a in ix)t.Add(start+a);
    }

    void BuildAdvertising()
    {
        for(int side=-1;side<=1;side+=2)
        {
            Cube("LED Advertising Board",new Vector3(side*34.25f,.72f,0),new Vector3(.22f,1.15f,103f),board);
            for(int i=0;i<18;i++)
            {
                float z=-49f+i*5.75f;
                Cube("Board Light Segment",new Vector3(side*34.10f,.72f,z),new Vector3(.035f,.82f,4.7f),
                    i%3==0?Make(new Color(.72f,.94f,.25f),.05f,true):trim);
            }
        }
        for(int end=-1;end<=1;end+=2)
            Cube("End Advertising Board",new Vector3(0,.72f,end*51.5f),new Vector3(65f,1.15f,.22f),board);
    }

    void BuildRoofAndLighting()
    {
        for(int side=-1;side<=1;side+=2)
        {
            Cube("Roof Beam",new Vector3(side*39f,10.2f,0),new Vector3(3f,.7f,116f),dark);
            for(int z=-50;z<=50;z+=25)
                Cube("Roof Support",new Vector3(side*39f,6.4f,z),new Vector3(.65f,7.6f,.65f),trim);
        }
        Cube("West Roof Canopy",new Vector3(-39f,11.1f,0),new Vector3(13f,.38f,116f),dark);
        Cube("East Roof Canopy",new Vector3(39f,11.1f,0),new Vector3(13f,.38f,116f),dark);
        if(!addFloodlights)return;
        foreach(int side in new[]{-1,1})
        foreach(int z in new[]{-1,1})
        {
            var pole=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pole.name="Stadium Floodlight Mast";
            pole.transform.position=new Vector3(side*38f,14f,z*49f);
            pole.transform.localScale=new Vector3(.22f,7f,.22f);
            pole.GetComponent<Renderer>().sharedMaterial=trim;
            var head=new GameObject("Floodlight Array");
            head.transform.position=new Vector3(side*38f,21f,z*49f);
            var lightSource=head.AddComponent<Light>();
            lightSource.type=LightType.Spot;
            lightSource.color=new Color(.82f,.9f,1f);
            lightSource.intensity=5.5f;
            lightSource.range=85f;
            lightSource.spotAngle=105f;
            lightSource.shadows=LightShadows.None;
            head.transform.rotation=Quaternion.Euler(90f,side>0?180f:0f,0f);
            Cube("Floodlight Housing",head.transform.position,new Vector3(3f,.35f,1f),lamp);
        }
    }

    void BuildPitchDressing()
    {
        // Small pitch-side technical areas and corner flags.
        foreach(int side in new[]{-1,1})
        {
            Cube("Technical Area",new Vector3(side*28f,.035f,0),new Vector3(5f,.035f,12f),turfAccent);
            for(int end=-1;end<=1;end+=2)
            {
                var flag=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                flag.name="Corner Flag Pole";
                flag.transform.position=new Vector3(side*34f,1f,end*52.5f);
                flag.transform.localScale=new Vector3(.035f,1f,.035f);
                flag.GetComponent<Renderer>().sharedMaterial=lamp;
            }
        }
    }

    void BuildExterior()
    {
        // Low silhouettes beyond the stands add depth without expensive detailed city assets.
        for(int i=0;i<14;i++)
        {
            float x=-78f+i*12f;
            float h=Random.Range(8f,22f);
            Cube("Distant Stadium District Building",new Vector3(x,h*.5f,Random.value>.5f?76f:-76f),
                new Vector3(8f,h,8f),dark);
        }
    }

    void Cube(string label,Vector3 p,Vector3 scale,Material material)
    {
        var go=GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name=label; go.transform.SetParent(transform,false);
        go.transform.position=p; go.transform.localScale=scale;
        var r=go.GetComponent<Renderer>(); if(r!=null)r.sharedMaterial=material;
        var c=go.GetComponent<Collider>(); if(c!=null)Destroy(c);
    }
}