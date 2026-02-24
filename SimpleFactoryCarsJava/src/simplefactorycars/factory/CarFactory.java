package simplefactorycars.factory;

import simplefactorycars.products.*;

public class CarFactory {

    public static Car createCar(String type, String model, int horsePower) {

        switch (type.toLowerCase()) {
            case "electric":
                return new ElectricCar(model, horsePower);
            case "diesel":
                return new DieselCar(model, horsePower);
            case "sport":
                return new SportCar(model, horsePower);
            default:
                throw new IllegalArgumentException("Invalid car type!");
        }
    }
}