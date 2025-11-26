namespace task5;

abstract class ElectronicDevice
{
    private string brand;
    private decimal price;


    public string Brand
    {
        get { return brand; }
        set { brand = value; }
    }

    public decimal Price
    {
        get { return price; }
        set { price = value; }
    }

    public abstract void showInfo();

    public ElectronicDevice(string brand, decimal price)
    {
        this.brand = brand;
        this.price = price;
    }
}

class Laptop : ElectronicDevice
{

    public Laptop(string brand, decimal price) : base(brand, price)
    {
    }

    public override void showInfo()
    {
        Console.WriteLine("Laptop Brand: " + Brand + ", Price: " + Price );
    }
    public void TurnOnBattery()
    {
        Console.WriteLine("Laptop battery is turned on.");
    }
}

class SmartPHone : ElectronicDevice
{
    public SmartPHone(string brand, decimal price) : base(brand, price)
    {
    }
    public void EnableCamera()
    {
        Console.WriteLine("Smartphone camera is enabled.");
    }
    public override void showInfo()
    {
        Console.WriteLine("SmartPhone Brand: " + Brand + ", Price: " + Price);
    }
}

class ElectronicStore
{
    ElectronicDevice devices;

    List<ElectronicDevice> deviceList = new List<ElectronicDevice>();
    public void AddDevice(ElectronicDevice device)
    {
        deviceList.Add(device);
    }
    public void RemoveDevice(ElectronicDevice device)
    {
        deviceList.Remove(device);
    }
    public void ShowAllDeviceDetail()
    {
        foreach (var device in deviceList)
        {
            if(device is Laptop laptop)
            {
                laptop.showInfo();
            }
            else if(device is SmartPHone smartphone)
            {
                smartphone.showInfo();
            }
        }
    }
}