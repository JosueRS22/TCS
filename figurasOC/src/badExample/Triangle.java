package badExample;
class Triangle extends Polygon {
    int base;
    int height;

    public Triangle(int base, int height) {
        this.type = 3;
        this.base = base;
        this.height = height;
    }

    public int getBase() {
        return base;
    }

    public int getHeight() {
        return height;
    }
}