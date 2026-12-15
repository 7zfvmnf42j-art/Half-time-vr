using UnityEngine;
using UnityEngine.XR;

/// <summary>
/// First-person controller-driven legs for One Touch. The Quest hand controllers
/// act as foot trackers (VRFS-style): no gait animation or automatic foot movement.
/// Hold/move each controller to place that foot; BallControl handles the kick input.
/// </summary>
public class VRFSControllerLegs : MonoBehaviour
{
    [Header("Appearance")]
    public Color sockColour = Color.white;
    public Color bootColour = new Color(.035f,.045f,.06f);
    public float legWidth = .14f;
    public float bootLength = .27f;
    [Header("Tracking")]
    public float hipDropFromHead = .78f;
    public float hipSpacing = .28f;
    public float footForwardOffset = .08f;

    InputDevice leftDevice, rightDevice;
    Transform head;
    Transform leftUpper, leftLower, leftBoot;
    Transform rightUpper, rightLower, rightBoot;
    Material sockMaterial, bootMaterial;
    bool warnedMissingTracking;

    void Start()
    {
        var cam=GetComponentInChildren<Camera>();
        if(cam==null) cam=Camera.main;
        head=cam!=null?cam.transform:null;
        sockMaterial=MakeMaterial(sockColour);
        bootMaterial=MakeMaterial(bootColour);
        CreateLeg("Left",out leftUpper,out leftLower,out leftBoot);
        CreateLeg("Right",out rightUpper,out rightLower,out rightBoot);
        RefreshDevices();
    }

    void OnEnable(){RefreshDevices();}

    void Update()
    {
        if(!leftDevice.isValid || !rightDevice.isValid)RefreshDevices();
        if(head==null)
        {
            var cam=Camera.main;
            if(cam!=null)head=cam.transform;
        }
        if(head==null)return;

        Vector3 hipCentre=head.position-Vector3.up*hipDropFromHead;
        UpdateFoot(leftDevice,-1,hipCentre,leftUpper,leftLower,leftBoot);
        UpdateFoot(rightDevice,1,hipCentre,rightUpper,rightLower,rightBoot);
    }

    void RefreshDevices()
    {
        leftDevice=InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
        rightDevice=InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
    }

    void CreateLeg(string side,out Transform upper,out Transform lower,out Transform boot)
    {
        upper=CreateSegment(side+" Upper Leg",sockMaterial);
        lower=CreateSegment(side+" Lower Leg",sockMaterial);
        var bootObject=GameObject.CreatePrimitive(PrimitiveType.Cube);
        bootObject.name=side+" Controller Foot Boot";
        bootObject.transform.SetParent(transform,false);
        bootObject.transform.localScale=new Vector3(.17f,.105f,bootLength);
        bootObject.GetComponent<Renderer>().sharedMaterial=bootMaterial;
        var collider=bootObject.GetComponent<Collider>();
        if(collider!=null)Destroy(collider);
        boot=bootObject.transform;
    }

    Transform CreateSegment(string label,Material material)
    {
        var go=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.name=label;
        go.transform.SetParent(transform,false);
        go.GetComponent<Renderer>().sharedMaterial=material;
        var collider=go.GetComponent<Collider>();
        if(collider!=null)Destroy(collider);
        return go.transform;
    }

    void UpdateFoot(InputDevice device,int side,Vector3 hipCentre,
        Transform upper,Transform lower,Transform boot)
    {
        if(!device.isValid || !device.TryGetFeatureValue(CommonUsages.devicePosition,out Vector3 localPosition))
        {
            upper.gameObject.SetActive(false);
            lower.gameObject.SetActive(false);
            boot.gameObject.SetActive(false);
            if(!warnedMissingTracking)
            {
                Debug.LogWarning("One Touch VR legs are waiting for Quest controller tracking.");
                warnedMissingTracking=true;
            }
            return;
        }
        warnedMissingTracking=false;
        device.TryGetFeatureValue(CommonUsages.deviceRotation,out Quaternion localRotation);
        Vector3 footPosition=transform.TransformPoint(localPosition);
        Quaternion footRotation=transform.rotation*localRotation;
        footPosition+=footRotation*Vector3.forward*footForwardOffset;

        Vector3 hip=hipCentre+head.right*(side*hipSpacing*.5f);
        Vector3 knee=Vector3.Lerp(hip,footPosition,.52f);
        knee+=Vector3.up*.045f;
        PlaceSegment(upper,hip,knee,legWidth*.72f);
        PlaceSegment(lower,knee,footPosition+Vector3.up*.045f,legWidth*.52f);
        boot.position=footPosition+Vector3.down*.035f;
        boot.rotation=footRotation;
        upper.gameObject.SetActive(true);
        lower.gameObject.SetActive(true);
        boot.gameObject.SetActive(true);
    }

    void PlaceSegment(Transform segment,Vector3 start,Vector3 end,float width)
    {
        Vector3 delta=end-start;
        segment.position=(start+end)*.5f;
        segment.rotation=Quaternion.FromToRotation(Vector3.up,delta.normalized);
        segment.localScale=new Vector3(width,delta.magnitude*.5f,width);
    }

    Material MakeMaterial(Color colour)
    {
        Shader shader=Shader.Find("Universal Render Pipeline/Lit");
        if(shader==null)shader=Shader.Find("Standard");
        var m=new Material(shader);m.color=colour;
        if(m.HasProperty("_Smoothness"))m.SetFloat("_Smoothness",.22f);
        return m;
    }
}