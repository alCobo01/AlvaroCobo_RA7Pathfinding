using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Node
{
    #region attributes
    public int PositionX { get; set; }
    public int PositionY { get; set; }
    public float Heuristic { get; set; }
    public Vector2 RealPosition { get; set; }
    public Node NodeParent { get; set; }
    public List<Way> WayList { get; set; }

    public float Gcost { get; set; }
    public float Fcost { get => Gcost + Heuristic; }
    #endregion
    
    public Node(int positionX, int positionY, Vector2 realPos)
    {
        PositionX = positionX;
        PositionY = positionY;
        RealPosition = realPos;
        Gcost = float.MaxValue;
    }
}
