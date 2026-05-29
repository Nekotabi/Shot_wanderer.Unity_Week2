using Unity.VisualScripting;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    private Transform myTr;
    private Vector3 moveVect;
    void Start()
    {
        //èâä˙âª
        myTr = this.GetComponent<Transform>();
        moveVect = (-myTr.position).normalized;
    }

    void Update()
    {
        if(Vector3.Distance(myTr.position, Vector3.zero) > 2f)
        {
            myTr.position -= moveVect;
        }
        else
        {

        }
    }

    private void OnDestroy()
    {
        
    }
}
