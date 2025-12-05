package badExample;

class Circle extends Polygon {
    int radius;

    public Circle(int radius) {
        this.type = 2;
        this.radius = radius;
    }

    public int getRadius() {
        return radius;
    }
}   