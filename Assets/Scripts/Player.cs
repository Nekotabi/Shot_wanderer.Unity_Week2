using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField]
    private GameObject bullet;          //弾丸オブジェ、ただし演出用
    private Transform playerTr;         //PlayerのTransform
    private Transform magazine;         //bulletのオブジェクトプール用
    private Mouse mouseInput;           //マウス入力
    private Camera mainCamera;          //メインカメラ

    private int enemyLayer;             //敵のレイヤー番号

    private float screenHeight;         //画面の立幅
    private const float range = 200f;   //射撃範囲
    private const float rotSpeed = 10f; //回転速度
    private const float pitchMax = 30f; //縦回転の上限
    private const float shotTime = 0.2f;//射撃演出の時間
    private const float sideAngle = 90f;//bulletを横向きにする際に使用
   
    public bool isDead;                 //●んだのら？
    private bool coolTime;              //射撃のクールタイム中か？

    void Start()
    {
        //プレイヤー系の情報を初期化する
        playerTr = this.GetComponent<Transform>();
        magazine = playerTr.GetChild(0).GetComponent<Transform>();
        mainCamera = playerTr.GetChild(1).GetComponent<Camera>();
        playerTr.eulerAngles = Vector3.zero;
        isDead = false;

        //レイヤー番号を取得する。
        enemyLayer = LayerMask.NameToLayer("Enemy");

        //スクリーンの高さを取得
        screenHeight = Screen.height;
    }

    void FixedUpdate()
    {
        mouseInput = Mouse.current;
        Vector3 mousePos = (mouseInput.position.ReadValue());
        //マウスの移動を検知し、プレイヤーのRotationを更新する。
        playerTr.eulerAngles = InputOverwrite(mousePos);

        if (!coolTime)
        {
            Ray ray = mainCamera.ScreenPointToRay(mousePos);            //マウス位置からrayへ変換
            Debug.DrawRay(ray.origin, ray.direction * range, Color.red); //rayをお試し表示

            RaycastHit hit; //Raycastの準備
            if (Physics.Raycast(ray, out hit, range))
            {
                //敵のレイヤーに照準が合っている時にクリックで発射！
                if (hit.collider.gameObject.layer == enemyLayer && mouseInput.leftButton.IsPressed())
                {
                    StartCoroutine(ShotBullet(hit.collider.gameObject));
                }
            }
        }
    }

    /// <summary>
    /// マウスの入力をプレイヤーの角度に変換する。
    /// </summary>
    /// <param name="_input"></param>
    /// <returns></returns>
    private Vector3 InputOverwrite(Vector3 _input)
    {
        Vector3 rot = new Vector3(_input.y, _input.x, 0f)
            * (rotSpeed * Time.deltaTime);              //マウス入力をangleに変換する(x・yを反転)
        rot.x = -rot.x / screenHeight * pitchMax;       //縦角を画面幅により制御する。
        return rot;                                     //出力    
    }

    /// <summary>
    /// 敵に向けて射撃する。
    /// </summary>
    private IEnumerator ShotBullet(GameObject TargetObj)
    {
        Debug.Log(TargetObj.name + "を撃破");

        coolTime = true;//クールタイムに入る

        //初期化
        GameObject shotObj;
        Vector3 startPos = Vector3.zero;
        Vector3 targetPos = TargetObj.transform.position;

        if (magazine.childCount != 0)//プールにあるなら
        {
            //magazineの1番上の弾丸を使用。
            shotObj = magazine.GetChild(0).gameObject;
            shotObj.transform.parent = null;
            shotObj.SetActive(true);
        }
        else    //なかったら
            shotObj = Instantiate(bullet, Vector3.zero, Quaternion.Euler(Vector3.right * sideAngle));

        for (float d = 0.0f; d < shotTime; d += Time.deltaTime) //演出開始
        {
            shotObj.transform.position = Vector3.Lerp(startPos, targetPos, d / shotTime);
            yield return null;
        }

        //敵と弾をプールして格納
        shotObj.transform.position = Vector3.zero;
        shotObj.transform.parent = magazine;
        shotObj.SetActive(false);

        TargetObj.SetActive(false);

        yield break;
    }
}
