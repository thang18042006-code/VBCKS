namespace HeThongVanBangSo.Models;

public record StudentPicker(List<NguoiNhan> Students, long? LinkedId, bool Editing);
