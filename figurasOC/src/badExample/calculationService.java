package badExample;

class CalculationService {
    public double getArea(Polygon p) {
        if (p.type == 1) {
            Square s = (Square) p;
            return s.getSide() * s.getSide();
        } else if (p.type == 2) {
            Circle c = (Circle) p;
            return Math.PI * c.getRadius() * c.getRadius();
        } else if (p.type == 3) {
            Triangle t = (Triangle) p;
            return 0.5 * t.getBase() * t.getHeight();
        }
        return 0;
    }
}