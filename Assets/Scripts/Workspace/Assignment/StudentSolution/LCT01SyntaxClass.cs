 using UnityEngine;
using Debug = AssignmentSystem.Services.AssignmentDebugConsole;

namespace Assignment.StudentSolution.LCT01
{
    public class Car
    {
        public void move()
        {
            Debug.Log("Car is moving");
        }
        public void honk()
        {
            Debug.Log("Car is honking");
        }
        public void turn()
        {
            Debug.Log("Car is turning");
        }
    }

    public class LCT01SyntaxClass
    {
        public void Start()
        {
            // Student code start HERE ...
            Car car = new ();
            car.move();
            car.turn();
            car.honk();
          
        }
    }
}
