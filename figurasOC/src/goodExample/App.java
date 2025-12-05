package goodExample;

public class App {
    public static void main(String[] args) {
        CalculationService service = new CalculationService();

        Polygon square = new Square(4);
        Polygon circle = new Circle(3.5);
        Polygon triangle = new Triangle(5, 2);

        System.out.println("Área cuadrado: " + service.getArea(square));
        System.out.println("Área círculo: " + service.getArea(circle));
        System.out.println("Área triángulo: " + service.getArea(triangle));
    }
}