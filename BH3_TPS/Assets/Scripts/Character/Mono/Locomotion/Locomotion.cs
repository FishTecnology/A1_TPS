using UnityEngine;
using System.Collections;
//using UnityStandardAssets.CrossPlatformInput;

/// <summary>
/// 角色基本功能
/// </summary>
[RequireComponent(typeof(CapsuleCollider))]
[RequireComponent(typeof(Rigidbody))]
    public class Locomotion : MonoBehaviour
    //CharacterMotor
    {
        [Header("Movement")]
        [SerializeField]
        PhysicMaterial _jumpPhysicsMaterial;
        [SerializeField]
        PhysicMaterial _groundPhysicsMaterial;
        [SerializeField]
        float _speed = 6f;
        [SerializeField]
        float _airSpeed = 4f;
        [SerializeField]
        float _turnSpeed = 10f;
        [SerializeField]
        float _airTurnSpeed = 5f;
        [SerializeField]
        float _rotationWaitAngle = 80;
        [SerializeField]
        AnimationCurve _slopeCurveModifier = new AnimationCurve(new Keyframe(0.0f, 1.0f), new Keyframe(90.0f, 1.0f), new Keyframe(180.0f, 0.0f));

        [Space(10)]
        [Header("Ground Check")]
        [SerializeField]
        float _groundCheckDistance = 0.4f;
        [SerializeField]
        float _groundCheckOffset = 0.1f;
        [SerializeField]
        float stickToGroundHelperDistance = 0.5f;
        [SerializeField]
        float shellOffset = 0.1f;
        [SerializeField]
        float steppOffsetUpper = 0.45f;
        [SerializeField]
        float steppOffsetLower = -0.5f;
        [SerializeField]
        float steppThreshold = 0.05f;
        [SerializeField]
        float stepSmooth = 1f;

        [Space(10)]
        [Header("Jump")]
        [SerializeField]
        bool _canJump = true;
        [SerializeField]
        bool _autoJump = true;
        [SerializeField]
        float _jumpUpPower = 6;
        [SerializeField]
        float _jumpForwardPower = 3;
        [SerializeField]
        float _autoJumpMagnitude = 0.3f;
        [SerializeField]
        float _autoJumpWaitTime = 0.2f;

        // objects        
        Rigidbody _rigidbody;
        CapsuleCollider _collider;

        Vector3 _input;
        Vector3 _movement;
        Vector3 _jumpDir;
        Vector3 _groundContactNormal;
        Quaternion _newRotation;

    float _lastAirTime = 0f;
    float _lastGroundTime = 0f;
    float _lastAutoJump = 0f;
        float _lastJump = 0f;
        float _lerpedLookAtWeight = 0f;
        float _useWaitTime = 1f;

        float _originalGroundCheckDistance;
        float _groundDistance;

        bool _onAttackAnimation;
        bool _onJumpUpAnimation;
        bool _onUsingAnimation;
        bool _using;
        bool _jumpHandled;
        bool _disableNextGroundcheck = false;

        public IUseable UseableObject { get; set; }


    #region Start and Update
    protected  void Start()
        {
          //  base.Start();
            _rigidbody = GetComponent<Rigidbody>();
            _collider = GetComponent<CapsuleCollider>();

            _originalGroundCheckDistance = _groundCheckDistance;
        }

        protected  void Update()
        {
           // base.Update();
           
        }

        protected  void LateUpdate()
        {
           // base.LateUpdate();
        }

    #endregion
    private bool _onGround;
    public bool IsGround { get { return _onGround; } }

//=================Callbacks
        public  void Move(Vector3 input){
            _input = input;
            if (_input.magnitude > 1.0f)
        {
            _input.Normalize();
        }

        UpdateMovement();
        UpdateRotation();
            GroundCheck();
        }


        public  void Jump()
        {
            if (CanJump())
            {
                AddJumpForce();
                _lastJump = Time.time;
            }
        }

      
    //=================Conditions==============
        public virtual bool CanMove()
        {
            return !_onUsingAnimation && !_onAttackAnimation;
        }

        public virtual bool CanJump()
        {
            return _canJump && _onGround && !_onAttackAnimation;
        }


        #region Movement

        private float SlopeMultiplier()
        {
            float angle = Vector3.Angle(_groundContactNormal, transform.forward);
            //Debug.Log(_slopeCurveModifier.Evaluate(angle));
            return _slopeCurveModifier.Evaluate(angle);
        }

        private void StickToGroundHelper()
        {
            RaycastHit hitInfo;
            if (Physics.SphereCast(transform.position, _collider.radius * (1.0f - shellOffset), Vector3.down, out hitInfo,
                                   ((_collider.height / 2f) - _collider.radius) +
                                   stickToGroundHelperDistance, Physics.AllLayers, QueryTriggerInteraction.Ignore))
            {
                if (Mathf.Abs(Vector3.Angle(hitInfo.normal, Vector3.up)) < 85f)
                {
                    _rigidbody.velocity = Vector3.ProjectOnPlane(_rigidbody.velocity, hitInfo.normal);
                }
            }
        }

        void StepOffset()
        {
            Vector3 rayStart = (transform.position + new Vector3(0, steppOffsetUpper, 0) + transform.forward * ((_collider).radius + 0.1f));
            float length = steppOffsetUpper - steppOffsetLower;

#if UNITY_EDITOR
            // helper to visualise the ground check ray in the scene view
            Debug.DrawLine(rayStart, rayStart + (Vector3.down * length), Color.yellow);
#endif

            if (_input.magnitude < 0.2f)
                return;

            LayerMask layerMask = ~(1 << gameObject.layer);

            var hit = new RaycastHit();
            Ray rayStep = new Ray(rayStart, Vector3.down);

            // Check if its a stair or a slope

            if (Physics.Raycast(rayStep, out hit, length, layerMask))
            {
                bool above = false;
                bool beneath = false;
                Vector3 capsuleBottom = (transform.position + _collider.center) + (Vector3.down * (_collider.height / 2f));

                if (hit.point.y >= (capsuleBottom.y + steppThreshold) && hit.point.y <= (capsuleBottom.y + steppOffsetUpper))
                {
                    // point is above
                    above = true;
                }
                else if (hit.point.y <= (capsuleBottom.y - steppThreshold) && hit.point.y >= (capsuleBottom.y - steppOffsetUpper))
                {
                    // point is beneath
                    beneath = true;
                }


                if (above || beneath)
                {
                    // cast if the point is reachable and nothing intersects, if yes it must be a slope

                    Vector3 ray2Start = hit.point + Vector3.up * 0.01f;
                    Vector3 ray2dir = capsuleBottom - ray2Start;
                    Ray ray2 = new Ray(ray2Start, ray2dir);
                    var hit2 = new RaycastHit();

#if UNITY_EDITOR
                    Debug.DrawLine(capsuleBottom, capsuleBottom + Vector3.right * .1f);
                    // helper to visualise the ground check ray in the scene view
                    Debug.DrawLine(ray2.origin, ray2.origin + (ray2.direction * ray2.direction.magnitude), Color.cyan);
#endif


                    if (!Physics.Raycast(ray2, out hit2, ray2.direction.magnitude, layerMask))
                    {
                        //Debug.Log("Slope");
                        if (Mathf.Abs(Vector3.Angle(hit.normal, Vector3.up)) < 85f)
                        {
                            _rigidbody.velocity = Vector3.ProjectOnPlane(_rigidbody.velocity, Vector3.Cross(capsuleBottom, ray2Start).normalized);
                        }
                    }
                    else
                    {
                        //Debug.Log("Stair");

                        // its a stair, teleport the player
                        Vector3 heightPoint = _rigidbody.position + _input * _speed;
                        if (above)
                            heightPoint.y = hit.point.y + 0.3f;
                        else
                            heightPoint.y = hit.point.y;

                        _rigidbody.position = Vector3.Lerp(_rigidbody.position, heightPoint, stepSmooth * Time.fixedDeltaTime);


                        // also kill the velocity 
                        _rigidbody.velocity = Vector3.zero;
                    }
                }
            }
        }

        void UpdateMovement()
        {
            if (!CanMove())
                return;

            // control and velocity handling is different when grounded and airborne:
            if (_onGround)
            {
                // Ground movement                
                _jumpHandled = false;

                // only move if rotated to the desired direction
                if (Quaternion.Angle(_rigidbody.rotation, _newRotation) <= _rotationWaitAngle)
                {
                    if (_input.magnitude > 0.1f)
                    {
                        _movement = _input * _speed;
                        //_rigidbody.MovePosition(_rigidbody.position + _movement * Time.fixedDeltaTime);
                        ApplyMovementForce(_movement * SlopeMultiplier());
                    }

                }
                else
                {
                    _movement.Set(0, 0, 0);
                }

                //StickToGroundHelper();
                StepOffset();
            }
            else
            {
                // Airmovement
                if (!_jumpHandled)
                {
                    if (_autoJump && _input.magnitude > _autoJumpMagnitude && (_lastAutoJump == 0 || Time.time >= _lastAutoJump + _autoJumpWaitTime))
                    {
                        // Auto jump!
                        AddJumpForce();
                        _lastAutoJump = Time.time;
                    }
                    else
                    {
                        _jumpHandled = true;
                    }

                }
                else
                {
                    if (!_onJumpUpAnimation)
                    {
                        // we allow some movement in air, but it's very different to when on ground
                        // (typically allowing a small change in trajectory)
                        _movement = _input * _airSpeed;

                        //velocity = Vector3.Lerp (velocity, airMove, Time.deltaTime * airControl);
                        //Vector3 extraGravityForce = (Physics.gravity * gravityMultiplier) - Physics.gravity;
                        //_rigidbody.MovePosition(_rigidbody.position + _movement);
                        ApplyMovementForce(_input * _airSpeed);
                    }
                }
            }
        }

        void ApplyMovementForce(Vector3 force)
        {
            // Calculate how fast we should be moving
            Vector3 targetVelocity = force;
            float _maxVelocityChange = 10f;

            // Apply a force that attempts to reach our target velocity
            Vector3 velocity = _rigidbody.velocity;
            Vector3 velocityChange = (targetVelocity - velocity);
            velocityChange.x = Mathf.Clamp(velocityChange.x, -_maxVelocityChange, _maxVelocityChange);
            velocityChange.z = Mathf.Clamp(velocityChange.z, -_maxVelocityChange, _maxVelocityChange);
            velocityChange.y = 0;
            _rigidbody.AddForce(velocityChange, ForceMode.VelocityChange);
        }

        void AddJumpForce()
        {
            // jump a bit forward despite of the input
            if (_input.magnitude < 0.3f)
            {
                _jumpDir = transform.forward * 0.3f;
            }
            else
            {
                _jumpDir = _input;
            }

            _rigidbody.velocity = _jumpDir * _jumpForwardPower + transform.up * _jumpUpPower;
            _jumpHandled = true;
            _onGround = false;
            _disableNextGroundcheck = true;
            _groundCheckDistance = 0.2f;
            // change material to jumpmaterial (no friction), so the character wont stick on walls
            _collider.material = _jumpPhysicsMaterial;
        }

        // Remove the velocity after landed, if not it will keep on jumping
        void OnLanded()
        {
            _collider.material = _groundPhysicsMaterial;
            _rigidbody.velocity.Set(0, 0, 0);
            _movement.Set(0, 0, 0);

            _groundCheckDistance = _originalGroundCheckDistance;
        }

        #endregion

        #region Rotation
        void UpdateRotation()
        {
            if (!CanMove())
                return;


            if (_input != Vector3.zero)
            {
                _newRotation = Quaternion.LookRotation(_input);
                float speed = 0;

                if (_onGround)
                    speed = _turnSpeed;
                else
                    speed = _airTurnSpeed;

                _rigidbody.MoveRotation(Quaternion.Lerp(_rigidbody.rotation, _newRotation, speed * Time.fixedDeltaTime));

            }
            else
            {
                // keep rotating if theres no new input
                Quaternion lerpedRotation = Quaternion.Lerp(_rigidbody.rotation, _newRotation, _turnSpeed * Time.fixedDeltaTime);
                _rigidbody.MoveRotation(lerpedRotation);
            }
        }

        #endregion

        #region Ground Check
        /// <summary>
        /// 着地检查
        /// </summary>
        void GroundCheck()
        {
            if (_disableNextGroundcheck)
            {
                _disableNextGroundcheck = false;
                return;
            }

            RaycastHit hitInfo;
            bool oldOnGround = _onGround;
            // 这里注意只检查角色的Layer       
            LayerMask layerMask = ~(1 << gameObject.layer);

            // bottom center of the capsule collider
            Vector3 groundCheckStart = (transform.position + _collider.center) + (Vector3.down * (_collider.height / 2f));
            groundCheckStart = groundCheckStart + (Vector3.up * _groundCheckOffset);


#if UNITY_EDITOR
            //Editor可视化
            Debug.DrawLine(groundCheckStart, groundCheckStart + (Vector3.down * _groundCheckDistance), Color.red);
            Debug.DrawLine(groundCheckStart + transform.forward * 0.25f, (groundCheckStart + transform.forward * 0.25f) + (Vector3.down * _groundCheckDistance * 2f), Color.blue);
#endif

            if (Physics.Raycast(groundCheckStart, Vector3.down, out hitInfo, _groundCheckDistance, layerMask, QueryTriggerInteraction.Ignore))
            {
                _onGround = true;
                _groundContactNormal = hitInfo.normal;
            }
            else
            {
                // Prevents autojump from stairs etc.
                if (oldOnGround && Physics.Raycast(groundCheckStart + transform.forward * 0.15f, Vector3.down, out hitInfo, _groundCheckDistance * 2, layerMask))
                {
                    _onGround = true;
                    _groundContactNormal = hitInfo.normal;
                }
                else
                {
                    _onGround = false;
                    _groundContactNormal = Vector3.up;
                }
            }

            if (!oldOnGround && _onGround)
            {
                OnLanded();
            }

            // remember when we were last in air, for jump delay
            if (!_onGround)
                _lastAirTime = Time.time;
            if (_onGround)
                _lastGroundTime = Time.time;

        }

        #endregion

        #region Animation

      

       

    }

    #endregion
