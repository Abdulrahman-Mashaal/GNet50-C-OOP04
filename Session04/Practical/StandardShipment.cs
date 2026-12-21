namespace Session04.Practical
{
    // Standard shipment: no additional properties, implements its own cost and output
    public class StandardShipment : Shipment
    {
        #region Constructors

        // Constructor chaining: passes all inherited members to the Shipment constructor
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        #endregion

        #region Properties

        // Implements the abstract property: DeliveryFee + (Weight × 5)
        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }

        protected override string ShipmentType
        {
            get { return "Standard Shipment"; }
        }

        #endregion

        #region Methods

        // Implements the abstract method: Tracking Code + Description + Estimated Cost
        public override void PrintShipment()
        {
            Console.WriteLine(ShipmentType);
            Console.WriteLine();
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }

        #endregion
    }
}
