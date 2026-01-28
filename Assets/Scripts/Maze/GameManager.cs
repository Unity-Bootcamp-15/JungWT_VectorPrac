using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField] private SliderController _sliderController;
    [SerializeField] private Button _createMazeButton;
    [SerializeField] private Text _mazeSizeText;

    [SerializeField] private Board _board;
    [SerializeField] private Player _player;

    private Camera _mainCamera;
    private int _size;

    private void Start()
    {
        _sliderController.SlideValueChange += SetSlideValue;
        _createMazeButton.onClick.AddListener(CreateMaze);

        _mainCamera = Camera.main;
    }

    private void SetSlideValue(float val)
    {
        _mazeSizeText.text = val.ToString();
        _size = (int)val;
    }

    private void CameraSetting()
    {
        _mainCamera.transform.position = new Vector3((_size - 1) / 2f, _size, -(_size - 1) / 2f);
        _mainCamera.transform.rotation = Quaternion.Euler(90, 0, 0);
        _mainCamera.clearFlags = CameraClearFlags.SolidColor;
        _mainCamera.backgroundColor = Color.black;
        _mainCamera.orthographic = true;

        _mainCamera.orthographicSize = _size / 2;
    }

    private void CreateMaze()
    {
        CameraSetting();
        _board.Initialize(_size);
        _board.Spawn();

        _player.Initialize(1, 1, _size - 2, _size - 2, _board);
    }
}
