using UnityEngine;
using UnityEngine.UI;

public class RoomSwitcher : MonoBehaviour
{
    [Header("방 목록 (왼쪽 -> 오른쪽 순서로 배치)")]
    [SerializeField] private GameObject[] rooms;

    [Header("각 방에 대응하는 UI 목록 (방과 같은 순서)")]
    [SerializeField] private GameObject[] roomUIs;

    [Header("시작 방 인덱스")]
    [SerializeField] private int currentRoomIndex = 0;

    [Header("순환 이동 여부 (체크 시 끝에서 반대 끝으로 이동)")]
    [SerializeField] private bool loopRooms = false;

    [Header("양쪽 이동 버튼")]
    [SerializeField] private Button leftButton;
    [SerializeField] private Button rightButton;

    private void Awake()
    {
        if (leftButton != null)
            leftButton.onClick.AddListener(PressLeftButton);

        if (rightButton != null)
            rightButton.onClick.AddListener(PressRightButton);
    }

    private void Start()
    {
        UpdateRooms();
    }

    // 왼쪽 버튼 클릭 시 호출 (이전 방으로 이동)
    public void PressLeftButton()
    {
        if (rooms == null || rooms.Length == 0) return;

        if (currentRoomIndex > 0)
        {
            currentRoomIndex--;
        }
        else if (loopRooms)
        {
            currentRoomIndex = rooms.Length - 1;
        }

        UpdateRooms();
    }

    // 오른쪽 버튼 클릭 시 호출 (다음 방으로 이동)
    public void PressRightButton()
    {
        if (rooms == null || rooms.Length == 0) return;

        if (currentRoomIndex < rooms.Length - 1)
        {
            currentRoomIndex++;
        }
        else if (loopRooms)
        {
            currentRoomIndex = 0;
        }

        UpdateRooms();
    }

    // 현재 방과 해당 방의 UI만 활성화하고 나머지는 비활성화
    private void UpdateRooms()
    {
        if (rooms == null || rooms.Length == 0) return;

        currentRoomIndex = Mathf.Clamp(currentRoomIndex, 0, rooms.Length - 1);

        for (int i = 0; i < rooms.Length; i++)
        {
            if (rooms[i] != null)
                rooms[i].SetActive(i == currentRoomIndex);
        }

        UpdateRoomUIs();
        UpdateButtonVisibility();
    }

    // 방 인덱스에 맞춰 전용 UI 전환
    private void UpdateRoomUIs()
    {
        if (roomUIs == null || roomUIs.Length == 0) return;

        for (int i = 0; i < roomUIs.Length; i++)
        {
            if (roomUIs[i] != null)
                roomUIs[i].SetActive(i == currentRoomIndex);
        }
    }

    // 순환 모드가 아닐 때 양 끝 버튼 숨김/표시 처리
    private void UpdateButtonVisibility()
    {
        if (loopRooms)
        {
            if (leftButton != null) leftButton.gameObject.SetActive(true);
            if (rightButton != null) rightButton.gameObject.SetActive(true);
            return;
        }

        if (leftButton != null)
            leftButton.gameObject.SetActive(currentRoomIndex > 0);

        if (rightButton != null)
            rightButton.gameObject.SetActive(currentRoomIndex < rooms.Length - 1);
    }
}