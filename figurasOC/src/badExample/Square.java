package badExample;

class Square extends Polygon {
    int side;

    public Square(int side) {
        this.type = 1;
        this.side = side;
    }

    public int getSide() {
        return side;
    }
}