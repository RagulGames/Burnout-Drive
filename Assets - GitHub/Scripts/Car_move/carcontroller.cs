using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class carcontroller : MonoBehaviour
{
    public enemy_move enemy_Move;
    public Text text;
    public ParticleSystem driftfire;
    public GameObject spine;
    public Slider slider;
    private float currentvalue;
    private float maxvalue = 100;
    public WheelCollider fr, fl, br, bl;
    public Transform frmesh, flmesh, brmesh, blmesh;
    private PlayerInput PlayerInput;
    private Carcon carcon;
    private bool ispress;
    private float presstime;
    private float start;
    private bool isright;
    private bool isleft;
    private bool brake;
    public GameObject body;
    public bool yes;
    public bool no;
    public TrailRenderer trail;
    public TrailRenderer trail2;
    public GameObject drift;
    
    public Rigidbody rb;
    public float speed;
    public float enemy_speed;
    private bool isshift;
    private float boostspeed =-600;
    private float maxspeed;
    private float normalspeed = -250;
    private float multi_eny_speed;
    public Volume volume;
    private ColorAdjustments colorAdjustments;
    public GameObject acc_gam;
    public AudioSource acc;
    public GameObject crash_gam;
    public AudioSource crash;
    public GameObject boost_gam;
    public AudioSource boosty;
    public GameObject crash2_gam;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        drift.gameObject.SetActive(false);
        PlayerInput = GetComponent<PlayerInput>();
        carcon = new Carcon();
        carcon.Enable();    
        carcon.car.right.started += Right_started;
        carcon.car.left.started += Left_started;
        carcon.car.right.canceled += Right_canceled;
        carcon.car.left.canceled += Left_canceled;
        carcon.car.brake.performed += Brake_performed;
        carcon.car.brake.canceled += Brake_canceled;
        carcon.car.brake.started += Brake_started;
        carcon.car.yes.started += Yes_started;
        carcon.car.no.started += No_started;
        carcon.car.boost.started += Boost_started;
        carcon.car.boost.canceled += Boost_canceled;
        crash_gam.SetActive(false);
        crash2_gam.SetActive(false);
        boost_gam.SetActive(false);
        maxspeed = -250;
        currentvalue = maxvalue;
        multi_eny_speed = 1;
        volume.profile.TryGet(out colorAdjustments);
        acc_gam.SetActive(false);
        driftfire.Stop();     
        
    }

    private void Boost_canceled(InputAction.CallbackContext context)
    {
        isshift = false;
    }

    private void Boost_started(InputAction.CallbackContext context)
    {
        isshift = true;
        
    }

    private void No_started(InputAction.CallbackContext context)
    {
        no = true;
    }

    private void Yes_started(InputAction.CallbackContext context)
    {
        yes = true;
    }

    private void Brake_started(InputAction.CallbackContext context)
    {
        brake = true;
    }

    private void Brake_canceled(InputAction.CallbackContext context)
    {
        brake = false;
    }

    private void Brake_performed(InputAction.CallbackContext context)
    {
        brake = true;
        
    }

    private void Left_started(InputAction.CallbackContext context)
    {
        
        start = Time.time;
        ispress = true;
        isleft = true;
 
    }

    private void Left_canceled(InputAction.CallbackContext context)
    {
         
        ispress = false;
        isleft = false;
       
    }
    private void Right_started(InputAction.CallbackContext context)
    {
        start = Time.time;
        ispress = true;
        isright = true;
      
    }
    
    private void Right_canceled(InputAction.CallbackContext context)
    {
        ispress = false;
        isright = false;
       
    }

    // Update is called once per frame
    private void FixedUpdate()
    {
        
        
        if((fr.steerAngle > 25 || fr.steerAngle < -25) && speed > 10)
        {
            trail.emitting = true;
            trail2.emitting = true;
            drift.gameObject.SetActive(true);
            driftfire.Play();
          
            
        }
        if(fr.steerAngle > -25 && fr.steerAngle <25) 
        {
            trail.emitting = false;
            trail2.emitting = false;
            drift.gameObject.SetActive(false);
            driftfire.Stop();
        }

        Vector3 velocity = rb.linearVelocity;
        speed = velocity.magnitude;
        enemy_speed = speed * multi_eny_speed;
        
        if(speed > 0)
        {
            acc_gam.SetActive(true);
            acc.pitch = speed * 0.05f;
        }
        else
        {
            acc_gam.SetActive(false);
        }

            
       
        wheelupdate();
        fr.steerAngle = presstime;
        fl.steerAngle = -presstime;
        if (ispress && isright)
        {
            presstime = Time.time - start;
            float angle = presstime *50;
            angle = Mathf.Clamp(angle, -45, 45);
            fl.steerAngle = Mathf.Abs(angle); 
            fr.steerAngle = Mathf.Abs(angle);
            transform.Rotate(new Vector3(transform.rotation.x, fl.steerAngle* 0.05f, transform.rotation.z));
            spine.transform.rotation = Quaternion.Euler(spine.transform.eulerAngles.x, spine.transform.eulerAngles.y, -(Mathf.Abs(angle * 0.3f)));
        }
    
        else if (ispress && isleft)
        {
            presstime = Time.time - start;
            float angle = presstime * -50;
            angle = Mathf.Clamp(angle, -45, 45);
            fl.steerAngle = -1 *Mathf.Abs(angle); 
            fr.steerAngle = -1 *Mathf.Abs(angle);
            spine.transform.rotation = Quaternion.Euler(spine.transform.eulerAngles.x, spine.transform.eulerAngles.y, Mathf.Abs(angle * 0.3f));
            transform.Rotate(new Vector3(transform.rotation.x,fl.steerAngle * 0.05f,transform.rotation.z));
        }
        else
        {
            
             spine.transform.rotation = Quaternion.Euler(spine.transform.eulerAngles.x, spine.transform.eulerAngles.y, spine.transform.eulerAngles.z *0);
        }
        if (transform.position.y <= 750)
        {
            SceneManager.LoadScene(0);
        }
        if (brake)
        {

            br.motorTorque = maxspeed;
            bl.motorTorque = maxspeed;
            br.brakeTorque = 0;
            bl.brakeTorque = 0;
            fr.brakeTorque = 0;
            fl.brakeTorque = 0;

        }
        else
        {
            br.brakeTorque = 250;
            bl.brakeTorque = 250;
            fr.brakeTorque = 250;
            fl.brakeTorque = 250;
        }
        if(enemy_Move.distance1 < 10 && enemy_Move.distance1 > 1.5f)
        {
            colorAdjustments.colorFilter.value = new Color(1f, 0.5f, 0.5f);
        }
        else if(enemy_Move.distance1 > 10)
        {
            colorAdjustments.colorFilter.value = Color.white;
        }
        
    }
   
    public void wheelupdate()
    {
        updatewheels(fr, frmesh);
        updatewheels(fl, flmesh);
        updatewheels(br, brmesh);
        updatewheels(bl, blmesh);
    }
    public void updatewheels(WheelCollider collider,Transform trans)
    {
        Vector3 pos;
        Quaternion rot;
        collider.GetWorldPose(out pos, out rot);
        trans.position = pos;
        trans.rotation = rot;
        
       
    }
  
    public void damage()
    {
        currentvalue = maxvalue - speed-5;
        maxvalue = currentvalue;
        slider.value = currentvalue;
        crash_gam.SetActive(true);
        crash.Play();
        crash.volume = speed * 0.05f;
    }
    public void damage2()
    {
        currentvalue = maxvalue - 20;
        maxvalue = currentvalue;
        slider.value = currentvalue;
        crash_gam.SetActive(true);
        crash.Play();
        crash.volume = speed *0.05f;
    }
  
    public void damage3()
    {
        currentvalue = 0;
        maxvalue = currentvalue;
        slider.value = currentvalue;
        crash2_gam.SetActive(true);
    }
    public void damage4()
    {
        currentvalue = maxvalue - 40;
        maxvalue = currentvalue;
        slider.value = currentvalue;
    }
    public void damage5()
    {
        currentvalue = maxvalue - 2.5f;
        maxvalue = currentvalue;
        slider.value = currentvalue;
    }

    public void Update()
    {
        if (isshift)
        {
            StartCoroutine(boost());
        }
        if(currentvalue <= 0)
        {
           
           StartCoroutine(death()); 
        }
        
    }
 
    public IEnumerator boost()
    {
        maxspeed = boostspeed;
        enemy_speed = speed - 20;
        multi_eny_speed = 0;
        boost_gam.SetActive (true);
        yield return new WaitForSeconds(3);
        boost_gam.SetActive(false);
        enemy_speed = speed ;
        multi_eny_speed = 1;
        maxspeed = normalspeed;
        
    }
    public IEnumerator death()
    {
        Time.timeScale = 0.25f;
        colorAdjustments.saturation.value = -100;
        yield return new WaitForSeconds(0.75f);
        SceneManager.LoadScene(0);
        Time.timeScale = 1;
        colorAdjustments.saturation.value = 0;
    }
    public void Home_level()
    {
        SceneManager.LoadScene(0);
    }

}