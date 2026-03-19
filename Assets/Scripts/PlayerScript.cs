using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerScript : MonoBehaviour{


private Camera cam;
private UnityEngine.AI.NavMeshAgent character;

    // Start is called before the first frame update
    void Start()
    {
        character = GetComponent<UnityEngine.AI.NavMeshAgent>();
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector3 mouseP = Mouse.current.position.value();

            Ray ray = cam.ScreenPointToRay(mouseP);

            raycastHit hit;
            bool h = Physics.Raycast(ray, out hit);
            
            if(h == true){
            Vector3 targetPosition = Mouse.current.position.value();
            print (targetPosition);
            }
        }
    }
}