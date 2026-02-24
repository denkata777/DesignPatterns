package simplefactorycars;

import simplefactorycars.products.Car;
import simplefactorycars.factory.CarFactory;

public class Main {

    public static void main(String[] args) {

        Car car1 = CarFactory.createCar("electric", "Tesla Model 3", 283);
        Car car2 = CarFactory.createCar("diesel", "VW Golf", 150);
        Car car3 = CarFactory.createCar("sport", "Ferrari F8", 710);

        System.out.println(car1);
        System.out.println(car2);
        System.out.println(car3);
    }
}