namespace FindTheExit.Core.Entities
{
    public struct PlayerInput
    {
        public bool MoveForward;
        public bool MoveBack;
        public bool StrafeLeft;
        public bool StrafeRight;
        public bool TurnLeft;
        public bool TurnRight;
        public bool Running;
        public bool CameraRaising;
        public double LookRadians;
    }
}
