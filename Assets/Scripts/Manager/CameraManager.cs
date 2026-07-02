using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Timeline;
using UnityEngine;
using UnityEngine.EventSystems;

public class CameraManager : MonoBehaviour
{
    public static CameraManager Instance { get; private set; }
    private float angle = 50;
    public float dist = 12.0f;
    private float defaultdist = 12.0f;
    private float mindist = 3.0f;
    private float maxdist = 20.0f;

    public float mouseScrollSpeed = 5.0f;
    public float moveSpeed = 20.0f;
    public float rotateSpeed = 360.0f;
    public float autoMoveSp = 10.0f;
    public float autoRotateSp = 10.0f;

    public Player followPlayer;
    public bool isScreenClick = false;
    public Transform EmptyObj;
    private Vector3 cameraPos;
    private bool follow = true;
    private bool changeTofollow = false;
    private bool isTacticalView = false;
    private bool changeBetweenTacticalAndNormal = false;
    private Vector3 cameraRight ;
    private Vector3 cameraUp;
    private Player newleader;
    private GridHelper currentGrid;

    private bool changeToNewLeader = false;

    private float hardDistance = 1.0f;
    public Transform linesParent;
    public Material linematerial;
    private LineRenderer lineRenderer;


    private void Start()
    {
        Init();
    }

    
    private void Init()
    {

        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
          if (followPlayer == null)
        {
            followPlayer = GroupManager.Instance.GetNthCharacterOnUI(1);
        }
        if (EmptyObj == null)
        {
            EmptyObj = new GameObject("Main Camera EmptyObj").transform;
            EmptyObj.position = followPlayer.transform.position;
        }
        dist = defaultdist;
        Quaternion angledir = (Quaternion.AngleAxis(angle, Vector3.right));
        transform.position = followPlayer.transform.position + angledir * Vector3.back.normalized * defaultdist;
        transform.rotation = (Quaternion.LookRotation(angledir*Vector3.forward));
      
        lineRenderer = LineRendererPool.Instance.GetLineRenderer();
        lineRenderer.transform.SetParent(linesParent);
        Debug.Log("CameraManager Init");
    }

    void LateUpdate()
    {
        if (!EventSystem.current.IsPointerOverGameObject())
        {
            dist -= Input.GetAxisRaw("Mouse ScrollWheel") * mouseScrollSpeed;
            dist = Mathf.Clamp(dist, mindist, maxdist);
        }

        if (follow && !changeTofollow && !changeBetweenTacticalAndNormal && !changeToNewLeader && followPlayer != null)
        {
            EmptyObj.position = followPlayer.transform.position;
            UpdateCameraPos(followPlayer.transform.position);
        }
        else if (!follow && !changeTofollow && !changeBetweenTacticalAndNormal && !changeToNewLeader)
        {
            UpdateCameraPos(EmptyObj.position);
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            hardDistance = followPlayer.isMoving ? 1.5f : 0.1f;
            
            if (!changeBetweenTacticalAndNormal && !changeToNewLeader)
            {
                changeTofollow = true; 
            }
        }
        if (changeTofollow)
        {
            ChangetoPlayer();
        }

        if (!changeBetweenTacticalAndNormal && Input.GetKeyDown(KeyCode.V))
        {
            cameraRight = transform.right;
            cameraUp = transform.up;
            hardDistance = followPlayer.isMoving ? 1.5f : 1.0f;
            if (!changeTofollow && !changeToNewLeader)
            {
                changeBetweenTacticalAndNormal = true;
            }
        }

        if (changeBetweenTacticalAndNormal)
        {
            if (isTacticalView)
            {
                ChangetoTacticle_e(follow ? followPlayer.transform.position : EmptyObj.position);
            }
            else
            {
                ChangetoTacticle_s(follow ? followPlayer.transform.position : EmptyObj.position);
            }
        }

        if (isTacticalView && !changeBetweenTacticalAndNormal)
        {
            ReturnTacticalGrid();
        }

        if (changeToNewLeader && !changeTofollow && !changeBetweenTacticalAndNormal)
        {
            ChangeLeader();
        }
        HandleMove();
        HandleRotation();
    }

    public void UpdateCameraPos(Vector3 target)
    {
        float unFY = transform.position.y;//在无跟随状态的y值
        if (!follow)
        {
            RaycastHit hit;
            if (Physics.Raycast(EmptyObj.position + Vector3.up * 50f, Vector3.down, out hit, 150, 1 << LayerMask.NameToLayer("Grid")))
            {
                GridHelper grid = hit.collider.GetComponent<GridHelper>();
                if (grid != null)
                {
                    unFY = grid.info.centerPos.y + Mathf.Sin(Mathf.Deg2Rad * angle) * dist;
                }
            }
        }
        Quaternion targetRotation=Quaternion.identity;

        if (!isTacticalView)
        {
            
            Vector3 toBack = -transform.forward;
            toBack.y = 0;
            cameraPos = target + (Quaternion.AngleAxis(angle, transform.right.normalized) * toBack.normalized) * dist;
            cameraPos.y = follow ? cameraPos.y : unFY;
            transform.position = Vector3.Lerp(transform.position, cameraPos, Time.deltaTime * autoMoveSp);
        }
        else{
        
            cameraPos = target + Vector3.up * dist;
            cameraPos.y = follow ? cameraPos.y : unFY;
            transform.position = Vector3.Lerp(transform.position, cameraPos, Time.deltaTime * autoMoveSp);
        }
        
        
    }
    private void ChangetoPlayer()
    {
        cameraPos = isTacticalView ? followPlayer.transform.position + Vector3.up * defaultdist : followPlayer.transform.position +
        (Quaternion.AngleAxis(angle, followPlayer.transform.right) * (-1*followPlayer.transform.forward) * defaultdist);
        // if (Vector3.Distance(transform.position, cameraPos) > hardDistance)
        // {


            transform.position = Vector3.Lerp(transform.position, cameraPos, Time.deltaTime * autoMoveSp);
        // }
        // else
        // {
        //     transform.position = cameraPos;
        // }
        Quaternion targetRotation=Quaternion.identity;

        if (isTacticalView)
        {
            targetRotation = Quaternion.LookRotation(Vector3.down, cameraUp);
        }
        else
        {
            Vector3 directionToTarget = Quaternion.AngleAxis(angle, followPlayer.transform.right) * followPlayer.transform.forward;
            targetRotation = Quaternion.LookRotation(directionToTarget);
        }

        this.transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * autoRotateSp);
        

        if (Vector3.Distance(transform.position, cameraPos) < hardDistance &&
            Quaternion.Angle(transform.rotation, targetRotation) < 0.1f)
        {



            dist = defaultdist;

            changeTofollow = false;
            follow = true;
        }

    }
    private void ChangetoTacticle_s(Vector3 target)
    {
        cameraPos = target + Vector3.up * dist;

        transform.position = Vector3.Lerp(transform.position, cameraPos, Time.deltaTime * autoMoveSp);
        cameraUp.y = 0;
        
        Quaternion targetrotate = Quaternion.LookRotation(Vector3.down, cameraUp);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetrotate, Time.deltaTime * autoRotateSp);
        

        if (Vector3.Distance(transform.position, cameraPos) < hardDistance &&
            Quaternion.Angle(transform.rotation, targetrotate) < 0.01f)
        {
                cameraRight = Vector3.zero;
                cameraUp = Vector3.zero;

            changeBetweenTacticalAndNormal = false; 
            isTacticalView = !isTacticalView;
        }
    }
    private void ChangetoTacticle_e(Vector3 target)
    {
        cameraPos = target + (Quaternion.AngleAxis(angle, cameraRight.normalized) * -cameraUp.normalized) * dist;
        transform.position = Vector3.Lerp(transform.position, cameraPos, Time.deltaTime * autoMoveSp);
        

        Quaternion targetrotation = Quaternion.LookRotation(Quaternion.AngleAxis(angle, cameraRight) * cameraUp);
        if (Quaternion.Angle(transform.rotation, targetrotation) > 0.01f)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, targetrotation, Time.deltaTime * autoRotateSp);
        }
        else
        {
            transform.rotation = targetrotation;
        }
        
         if (Vector3.Distance(transform.position, cameraPos) < hardDistance &&
            Quaternion.Angle(transform.rotation, targetrotation) < 0.1f)
        {
            

       
            cameraRight = Vector3.zero;
            cameraUp = Vector3.zero;
            changeBetweenTacticalAndNormal = false; 
            isTacticalView = !isTacticalView;

            
            StopDrawGrid();
        }
    }
    private void StopDrawGrid()
    {
        if (currentGrid != null)
        {
            LineRendererPool.Instance.ReturnLineRenderer(lineRenderer);
            currentGrid = null;
        }
    }

    private void ReturnTacticalGrid()
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position, Vector3.down, out hit, 100, 1 << LayerMask.NameToLayer("Grid")))
        {
            GridHelper grid = hit.collider.GetComponent<GridHelper>();
            if (grid != null)
            {
                if (currentGrid == null || currentGrid != grid)
                    DrawTacticalGrid(grid);
            }
        }
        else
        {
            StopDrawGrid();
        }
    }
    private void DrawTacticalGrid(GridHelper grid)
    {
        LineRendererPool.Instance.ReturnLineRenderer(lineRenderer); 

        lineRenderer = LineRendererPool.Instance.GetLineRenderer(); 
        lineRenderer.material = linematerial;
        lineRenderer.transform.SetParent(linesParent);
        lineRenderer.positionCount = 6;
        lineRenderer.SetPositions(new Vector3[] { grid.info.vertices[0],
                            grid.info.vertices[1], grid.info.vertices[2],
                            grid.info.vertices[3], grid.info.vertices[4],
                            grid.info.vertices[5]});

        currentGrid = grid;
        
    }
    
    private void HandleMove()
    {
        if (Input.GetKey(KeyCode.W))
        {
            Vector3 selfForward = Vector3.zero;
            if (isTacticalView)
            {
                selfForward = this.transform.up;
            }
            else
            {
                selfForward = this.transform.forward;
            }
            selfForward.y = 0;
            EmptyObj.Translate(selfForward.normalized * moveSpeed * Time.deltaTime, Space.World);
            follow = false;
        }
        if (Input.GetKey(KeyCode.S))
        {
            Vector3 selfBack = Vector3.zero;
            if (isTacticalView)
            {
                selfBack = -this.transform.up;
            }
            else
            {
                selfBack = -this.transform.forward;
            }
            selfBack.y = 0;
            EmptyObj.Translate(selfBack.normalized * moveSpeed * Time.deltaTime, Space.World);
            follow = false;
        }
        if (Input.GetKey(KeyCode.A))
        {
            Vector3 selfLeft = -this.transform.right;
            selfLeft.y = 0;
            EmptyObj.Translate(selfLeft.normalized * moveSpeed * Time.deltaTime, Space.World);
            follow = false;
        }
        if (Input.GetKey(KeyCode.D))
        {
            Vector3 selfRight = this.transform.right;
            selfRight.y = 0;
            EmptyObj.Translate(selfRight.normalized * moveSpeed * Time.deltaTime, Space.World);
            follow = false;
        }
    }
    private void ChangeLeader()
    {
         if(changeTofollow || changeBetweenTacticalAndNormal)
        {
            return;
        }

        if (isTacticalView) 
        {
            cameraPos = newleader.transform.position + Vector3.up * dist;
        }
        else 
        {
            Vector3 selfBack = -transform.forward;
            selfBack.y = 0;
            cameraPos = newleader.transform.position + (Quaternion.AngleAxis(angle, transform.right.normalized) * selfBack.normalized) * dist;
        }
        if (Vector3.Distance(transform.position, cameraPos) > hardDistance)
        {
            transform.position = Vector3.Lerp(transform.position, cameraPos, Time.deltaTime * autoMoveSp);
        }
        else
        {
            transform.position = cameraPos;
        }

        
        if (Vector3.Distance(transform.position, cameraPos) < hardDistance)
        {


            Debug.Log("队长已更换:" + newleader.name);
            followPlayer = newleader;

            changeToNewLeader = false; 
            follow = true;
        }
    }
    
    public void ChangetoNewLeader(Player character)
    {
        if (character != null)
        {
            changeToNewLeader = true;
            this.newleader = character;
            hardDistance = followPlayer.isMoving ? 1.5f : 1.0f;
        }
    }
    private void HandleRotation()
    {
        if (InputManager.Instance.IsUIOpen == false && !changeTofollow && !changeBetweenTacticalAndNormal &&!isScreenClick&& Input.GetMouseButton(0))
        {
            isScreenClick = true;
            transform.RotateAround(follow ? followPlayer.transform.position : EmptyObj.position,
            Vector3.up, Time.deltaTime
            * rotateSpeed * Input.GetAxis("Mouse X")*2.0f);
        }
        if (!changeTofollow && !changeBetweenTacticalAndNormal && Input.GetKey(KeyCode.E))
        {
            //逆时针旋转
            transform.RotateAround(follow ? followPlayer.transform.position : EmptyObj.position,
            Vector3.up, Time.deltaTime * -rotateSpeed );
        }
        if (Input.GetKey(KeyCode.Q))
        {
            // 顺时针旋转
            transform.RotateAround(follow ? followPlayer.transform.position : EmptyObj.position,
                Vector3.up, Time.deltaTime * rotateSpeed);
        }
        isScreenClick = false;
    }
}