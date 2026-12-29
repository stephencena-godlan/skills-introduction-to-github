class WeighingMachine
{
    private double _weight;
    private double _tareAdjustment;
    
    public WeighingMachine(int precision)
    {
        Precision = precision;
        _tareAdjustment = 5;
    }
    // TODO: define the 'Precision' property
    public int Precision { get; private set;}

    // TODO: define the 'Weight' property
    public double Weight 
    { get { return _weight; } 
      set {
              if (value<0) {throw new ArgumentOutOfRangeException("Negative weight");}
              _weight = value;
          } 
    }

    // TODO: define the 'TareAdjustment' property
    public double TareAdjustment
    {
        get{ return _tareAdjustment; }
        set{ _tareAdjustment = value; }
    }

    // TODO: define the 'DisplayWeight' property
    public string DisplayWeight
    {
        get {
                var displayWeight = Weight-TareAdjustment;
                var result = displayWeight.ToString($"F{Precision}");
                return $"{result} kg"; 
            }
    }
    
}
