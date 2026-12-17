using UnityEngine;

public class EnemyChaseState : EnemyBaseState
{
    //static Vector3 originalPosition = Vector3.zero;
    Vector3 currentPosition = Vector3.zero;
    Vector3 targetPosition = Vector3.zero;
    
    public override void EnterState(EnemyStateMachine context)
    {
        Debug.Log("in CHASE state");
        context.render.material.color = Color.purple;
        
        //activate the attack sensor
        context.HitBox.gameObject.SetActive(false);
        context.AttackRange.gameObject.SetActive(true);
        context.ChaseRange.gameObject.SetActive(true);
        //allow the enemy to move
//        context.agent.isStopped = true;
//        context.agent.ResetPath();
        //play animation
        context.animator.Play("walk");
        // context.agent.isStopped = true;
        // context.agent.path.ClearCorners();
        // context.agent.ResetPath();
        // context.agent.SetDestination(context.ChaseRange.getTargetPosition());
        // context.agent.isStopped = false;
        // Debug.Log(context.agent.hasPath);
        //context.agent.Move(context.ChaseRange.getTargetPosition());
        //originalPosition = context.gameObject.transform.position;
        //
    }

    public override void UpdateState(EnemyStateMachine context)
    {
        //if got hit, go to hit state
        if (context.HurtBox.playerIsInRange())
        {
            GotHit(context);
        }
        if (context.AttackRange.playerIsInRange())
        {
            context.SwitchState(context.AttackState);
        }

        targetPosition = context.ChaseRange.getTargetPosition();
        currentPosition = context.gameObject.transform.position;
        targetPosition.y = currentPosition.y;
        
        //if reached destination or player is out of range, go to idle state
        if (Vector3.Distance(currentPosition, targetPosition) < 4.0f || !context.ChaseRange.playerIsInRange())
        {
             context.SwitchState(context.AlertState);
        }
        
        //chase player
        float step = context.movementSpeed * Time.deltaTime;
        context.gameObject.transform.LookAt(targetPosition);
        context.gameObject.transform.position = Vector3.MoveTowards(currentPosition, targetPosition, step);

        //context.agent.SetDestination(context.ChaseRange.getTargetPosition());
        //context.agent.destination = context.ChaseRange.getTargetPosition();
        
        //switch to attack state if player is in attack range
        
         // check if agent is still moving
         // if (!context.agent.pathPending)
         // {
         //     if (!context.agent.hasPath)// || context.agent.velocity.sqrMagnitude == 0.0f)
         //     {
         //         //Debug.Log("why");
         //         //switch to idle state once done moving
         //         context.SwitchState(context.AlertState);
         //     }
         // }
         
         
         
         //Debug.Log(Vector3.Distance(currentPosition, targetPosition));
    }
}
