using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerWalk : MonoBehaviour, IDataPersistence
{
    public InputActionAsset InputActions;

    public InputAction m_moveAction;

    private Vector3 m_moveDirection;
    private Rigidbody m_rigidbody;

    public float walkSpeed = 5f;

    private void Awake()
    {
        m_moveAction = InputSystem.actions.FindAction("Move");

        m_rigidbody = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        m_moveDirection = m_moveAction.ReadValue<Vector2>();
    }

    private void FixedUpdate()
    {
        Vector3 move = new Vector3(m_moveDirection.x, 0, m_moveDirection.y);
        m_rigidbody.MovePosition(transform.position + move * walkSpeed * Time.fixedDeltaTime);
    }

    public void LoadData(GameData data)
    {
        transform.position = data.playerPosition;
    }

    public void SaveData(ref GameData data)
    {
        data.playerPosition = transform.position;
    }
}
