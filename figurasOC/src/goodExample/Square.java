package goodExample;

class Square extends Polygon {
    int side;

    public Square(int side) {
        this.side = side;
    }

    public double getArea() {
        return side * side;
    }
}