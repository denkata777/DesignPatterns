package simplefactorycars.products;

public abstract class Car {

    protected String model;
    protected int horsePower;

    public Car(String model, int horsePower) {
        this.model = model;
        this.horsePower = horsePower;
    }

    @Override
    public String toString() {
        return this.getClass().getSimpleName() +
                " - Model: " + model +
                ", HP: " + horsePower;
    }
}