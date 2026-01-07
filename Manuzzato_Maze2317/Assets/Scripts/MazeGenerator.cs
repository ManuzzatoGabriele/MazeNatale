using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static UnityEditor.Experimental.GraphView.GraphView;

public class MazeGenerator : MonoBehaviour
{
    [SerializeField]
    private MazeCell _mazeCellPrefab;

    [SerializeField]
    private int _mazeWidth;

    [SerializeField]
    private int _mazeDepth;

    [SerializeField]
    private float _cellSize;

    [SerializeField]
    private Transform Player;
    [SerializeField]
    private Vector3 _playerStartPosition;

    [SerializeField]
    private int _sizeIncreased;

    [SerializeField] private TimerScript timer;
    [SerializeField] private LevelScript level;

    private MazeCell[,] _mazeGrid;
    private int _currentLevel = 1;



    void Start()
    {
        StartNewLevel();
    }

    private void StartNewLevel()
    {
        if (_mazeGrid != null)
        {
            foreach (MazeCell cell in _mazeGrid)
            {
                if (cell != null && cell.gameObject != null)
                {
                    Destroy(cell.gameObject);
                }
            }
        }

        _mazeGrid = null;

        _mazeGrid = new MazeCell[_mazeWidth, _mazeDepth];

        for (int i = 0; i < _mazeWidth; i++)
        {
            for (int j = 0; j < _mazeDepth; j++)
            {
                Vector3 position = new Vector3(i * _cellSize, 0, j * _cellSize);
                
                _mazeGrid[i, j] = Instantiate(_mazeCellPrefab, position, Quaternion.identity);
                
                _mazeGrid[i, j].transform.localScale = Vector3.one * _cellSize; 
            }
        }

        GenerateMaze(null, _mazeGrid[0, 0]);

        CreateExit();
    }

    private void GenerateMaze(MazeCell prevCell, MazeCell currCell)
    {
        currCell.Visit();
        ClearWalls(prevCell, currCell);

        MazeCell nextCell;

        do
        {
            nextCell = GetNextUnvisitedCell(currCell);

            if (nextCell != null)
            {
                GenerateMaze(currCell, nextCell);
            }
        } while (nextCell != null);
    }

    private MazeCell GetNextUnvisitedCell(MazeCell currCell)
    {
        var unvisitedCells = GetUnvisitedCells(currCell);

        return unvisitedCells.OrderBy(_ => Random.Range(1, 10)).FirstOrDefault();
    }

    private IEnumerable<MazeCell> GetUnvisitedCells(MazeCell currCell)
    {
        int x = Mathf.RoundToInt(currCell.transform.position.x / _cellSize);
        int z = Mathf.RoundToInt(currCell.transform.position.z / _cellSize);

        if (x + 1 < _mazeWidth) 
        {
            var RightCell = _mazeGrid[x + 1, z];
            if (!RightCell.IsVisited) yield return RightCell;
        }

        if (x - 1 >= 0)
        {
            var LeftCell = _mazeGrid[x - 1, z];
            if (!LeftCell.IsVisited) yield return LeftCell;
        }

        if (z + 1 < _mazeDepth)
        {
            var FrontCell = _mazeGrid[x, z + 1];
            if (!FrontCell.IsVisited) yield return FrontCell;
        }

        if (z - 1 >= 0)
        {
            var BackCell = _mazeGrid[x, z - 1];
            if (!BackCell.IsVisited) yield return BackCell;
        }
    }

    private void ClearWalls(MazeCell prevCell, MazeCell currCell)
    {
        if (prevCell == null)
            return;

        if (prevCell.transform.position.x < currCell.transform.position.x)
        {
            prevCell.ClearRightWall();
            currCell.ClearLeftWall();
            return;
        }

        if (prevCell.transform.position.x > currCell.transform.position.x)
        {
            prevCell.ClearLeftWall();
            currCell.ClearRightWall();
            return;
        }

        if (prevCell.transform.position.z < currCell.transform.position.z)
        {
            prevCell.ClearFrontWall();
            currCell.ClearBackWall();
            return;
        }

        if (prevCell.transform.position.z > currCell.transform.position.z)
        {
            prevCell.ClearBackWall();
            currCell.ClearFrontWall();
            return;
        }
    }

    private void CreateExit()
    {
        MazeCell exitCell = _mazeGrid[_mazeWidth - 1, _mazeDepth - 1];

        exitCell.ClearFrontWall();

        GameObject exitTrigger = new GameObject("ExitTrigger");
        
        exitTrigger.transform.position = exitCell.transform.position + new Vector3(0, 0.5f * _cellSize, 1f * _cellSize);
        
        exitTrigger.transform.SetParent(exitCell.transform);

        BoxCollider triggerCollider = exitTrigger.AddComponent<BoxCollider>();
        triggerCollider.isTrigger = true;
        
        triggerCollider.size = new Vector3(0.8f * _cellSize, 2f * _cellSize, 0.2f * _cellSize);

        exitTrigger.AddComponent<ExitTrigger>().Initialize(this);
    }

    public void OnPlayerReachedExit()
    {
        if (timer != null)
            timer.ResetTimer();

        if (level != null)
            level.UpdateLevel(_currentLevel);

        if (Player != null)
        {
            Player.position = _playerStartPosition;
        }

        _currentLevel++;
        _mazeWidth = 20 + (_sizeIncreased * (_currentLevel - 1));
        _mazeDepth = 20 + (_sizeIncreased * (_currentLevel - 1));

        StartNewLevel();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.N))
        {
            OnPlayerReachedExit();
        }
    }
}

public class ExitTrigger : MonoBehaviour
{
    [SerializeField]
    private MazeGenerator _mazeGenerator;

    public void Initialize(MazeGenerator generator)
    {
        _mazeGenerator = generator;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _mazeGenerator.OnPlayerReachedExit();
        }
    }
}
