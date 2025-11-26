namespace task5;

class Program
{
    static void Main(string[] args)
    {
        ElectronicStore store = new ElectronicStore();
        Laptop laptop1 = new Laptop("Laptop", 1500);
        SmartPHone smartphone1 = new SmartPHone("Smartphone", 900);
        store.AddDevice(laptop1);
        store.AddDevice(smartphone1);

    store.ShowAllDeviceDetail();

    }
}
