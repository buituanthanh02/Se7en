using UnityEngine;

namespace Se7en.Interaction
{
    /// <summary>
    /// Giao diện chung cho mọi vật thể nhân vật có thể đứng cạnh và bấm UI icon để tương tác (Cửa, Nút bấm).
    /// </summary>
    public interface IInteractable
    {
        /// <summary>Nhãn ngắn hiển thị trên UI icon tương tác (ví dụ: "Mở cửa", "Bấm nút").</summary>
        string PromptLabel { get; }

        /// <summary>Vật thể hiện còn tương tác được hay đã dùng rồi.</summary>
        bool CanInteract { get; }

        /// <summary>Vị trí tâm dùng để tính khoảng cách với nhân vật.</summary>
        Vector3 InteractionPosition { get; }

        /// <summary>Thực hiện hành động tương tác khi người chơi bấm chuột trái vào UI icon.</summary>
        void Interact(GameObject interactor);
    }
}
