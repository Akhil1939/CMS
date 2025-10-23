export interface TimeSlot {
  startTime: string; // ISO string or "HH:mm" format
  endTime: string;   // ISO string or "HH:mm" format
}

export interface TimeSlotDto {
  startTime: string;
  endTime: string;
  isAvailable: boolean;
}