from Descuento import Descuento

class DescuentoBlackFriday(Descuento):
    def aplicar(self, precio: float) -> float:
        return precio * 0.70  # 30%