using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject startToken;
    [SerializeField] private GameObject goalToken;
    [SerializeField] private GameObject exploredToken;
    [SerializeField] private GameObject openToken;
    [SerializeField] private GameObject pathToken;
    [SerializeField] private float delayTime = 0.5f;
    
    public static GameManager Instance;
    public int size;
    public BoxCollider2D panel;
    
    private Node[,] _nodeMatrix;
    private int _startPosX, _startPosY;
    private int _endPosX, _endPosY;
    
    private readonly List<Node> _openList = new();
    private readonly List<Node> _closedList = new();
    private List<Node> _path = new();
    private Node _start, _goal;
    
    private void Awake()
    {
        Instance = this;
        Calculs.CalculateDistances(panel, size);
    }
    
    private void Start()
    {
        _startPosX = Random.Range(0, size);
        _startPosY = Random.Range(0, size);
        
        do
        {
            _endPosX = Random.Range(0, size);
            _endPosY = Random.Range(0, size);
        } while(_endPosX == _startPosX || _endPosY == _startPosY);
        
        _nodeMatrix = new Node[size, size];
        CreateNodes();
        
        _start = _nodeMatrix[_startPosX, _startPosY];
        _goal = _nodeMatrix[_endPosX, _endPosY];
        _start.Gcost = 0;
        
        Instantiate(startToken, _start.RealPosition, Quaternion.identity);
        Instantiate(goalToken, _goal.RealPosition, Quaternion.identity);

        StartCoroutine(FindPathCoroutine());
    }

    private IEnumerator FindPathCoroutine()
    {
        _openList.Add(_start);
        
        while (_openList.Count > 0)
        {
            var current = _openList
                .OrderBy(n => n.Fcost)
                .ThenBy(n => n.Heuristic)
                .FirstOrDefault();

            if (current == _goal)
            {
                _path = ReconstructPath();
                foreach (var node in _path)
                {
                    Instantiate(pathToken, node.RealPosition, Quaternion.identity);
                    yield return new WaitForSeconds(delayTime);
                }
                yield break;
            }

            _openList.Remove(current);
            _closedList.Add(current);

            if (current != _start && current != _goal)
            {
                Instantiate(exploredToken, current.RealPosition, Quaternion.identity);
            }
            yield return new WaitForSeconds(delayTime);
            
            foreach (var way in current.WayList)
            {
                var neighbour = way.NodeDestiny;
                if (_closedList.Contains(neighbour)) continue;

                var fullCost = current.Gcost + way.Cost;
                if (fullCost < neighbour.Gcost)
                {
                    neighbour.NodeParent = current;
                    neighbour.Gcost = fullCost;
                    if (!_openList.Contains(neighbour))
                    {
                        _openList.Add(neighbour);
                        if (neighbour != _goal) Instantiate(openToken, neighbour.RealPosition, Quaternion.identity);
                    }
                }
            }
        }
    }

    private List<Node> ReconstructPath()
    {
        var path = new List<Node>();
        var current = _goal;

        while (current != null)
        {
            path.Add(current);
            current = current.NodeParent;
        }

        path.Reverse();
        return path;
    }
    
    private void CreateNodes()
    {
        for(var i = 0; i < size; i++)
        {
            for(var j = 0; j < size; j++)
            {
                _nodeMatrix[i, j] = new Node(i, j, Calculs.CalculatePoint(i,j));
                _nodeMatrix[i,j].Heuristic = Calculs.CalculateHeuristic(_nodeMatrix[i,j],_endPosX,_endPosY);
            }
        }
        for (var i = 0; i < size; i++)
        {
            for (var j = 0; j < size; j++)
            {
                SetWays(_nodeMatrix[i, j], i, j);
            }
        }
        
        //DebugMatrix();
    }
    
    private void DebugMatrix()
    {
        for (var i = 0; i < size; i++)
        {
            for (var j = 0; j < size; j++)
            {
                Instantiate(startToken, _nodeMatrix[i, j].RealPosition, Quaternion.identity);
                Debug.Log("Element (" + j + ", " + i + ")");
                Debug.Log("Position " + _nodeMatrix[i, j].RealPosition);
                Debug.Log("Heuristic " + _nodeMatrix[i, j].Heuristic);
                Debug.Log("Ways: ");
                foreach (var way in _nodeMatrix[i, j].WayList)
                {
                    Debug.Log(" (" + way.NodeDestiny.PositionX + ", " + way.NodeDestiny.PositionY + ")");
                }
            }
        }
    }
    
    private void SetWays(Node node, int x, int y)
    {
        node.WayList = new List<Way>();
        if (x>0)
        {
            node.WayList.Add(new Way(_nodeMatrix[x - 1, y], Calculs.LinearDistance));
            if (y > 0)
            {
                node.WayList.Add(new Way(_nodeMatrix[x - 1, y - 1], Calculs.DiagonalDistance));
            }
        }
        if(x<size-1)
        {
            node.WayList.Add(new Way(_nodeMatrix[x + 1, y], Calculs.LinearDistance));
            if (y > 0)
            {
                node.WayList.Add(new Way(_nodeMatrix[x + 1, y - 1], Calculs.DiagonalDistance));
            }
        }
        if(y>0)
        {
            node.WayList.Add(new Way(_nodeMatrix[x, y - 1], Calculs.LinearDistance));
        }
        if (y<size-1)
        {
            node.WayList.Add(new Way(_nodeMatrix[x, y + 1], Calculs.LinearDistance));
            if (x>0)
            {
                node.WayList.Add(new Way(_nodeMatrix[x - 1, y + 1], Calculs.DiagonalDistance));
            }
            if (x<size-1)
            {
                node.WayList.Add(new Way(_nodeMatrix[x + 1, y + 1], Calculs.DiagonalDistance));
            }
        }
    }

}
