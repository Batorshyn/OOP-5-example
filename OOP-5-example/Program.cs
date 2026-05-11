using OOP_5_example;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Random rnd = new Random();


for (int i = 0; i < 5; i++)
{
    IParent aircraft = null;

    double speed = rnd.Next(500, 2500);
    double altitude = rnd.Next(3000, 15000);
    int type = rnd.Next(1, 4);


    switch (type)
    {
        case 1:
            aircraft = new Child1(speed, altitude);
            break;
        case 2:
            aircraft = new Child2(speed, altitude);
            break;
        case 3:
            int bombs = rnd.Next(2, 20);
            aircraft = new Child3(speed, altitude, bombs);
            break;
    }

    if (aircraft != null)
    {

        aircraft.Price();

        Console.WriteLine(aircraft.Info());
    }
}