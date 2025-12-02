using api_panificadora.DTOs;

public class PedidoDTO
{
    public int Id { get; set; } 
    public int ClienteId { get; set; } 
    public List<PedidoItemDTO> Itens { get; set; } = new();
}