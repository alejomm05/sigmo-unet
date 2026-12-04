export type UserRole = 'Admin' | 'Veterinarian' | 'Supervisor' | 'Milker';

export type MilkingShift = 'Morning' | 'Afternoon' | 'Evening';

export type MilkingSystemType = 'Manual' | 'Mechanical' | 'Automated';

export type PaddockStatus = 'Available' | 'Occupied' | 'Resting' | 'Maintenance';

export interface Farm {
  id: string;
  name: string;
  location: string;
  ownerName: string;
  areaHectares: number;
  isActive: boolean;
}

export interface Cow {
  id: string;
  farmId: string;
  earTag: string;
  name: string;
  birthDate: string | null;
  batchId: string | null;
  paddockId: string | null;
  isMilkWithheld: boolean;
  withholdingUntil: string | null;
  isActive: boolean;
}

export interface MilkingRecord {
  id: string;
  farmId: string;
  cowId: string;
  earTag: string;
  shift: MilkingShift;
  systemType: MilkingSystemType;
  liters: number;
  milkedAt: string;
  notes: string | null;
  createdAt: string;
}

export interface Supply {
  id: string;
  farmId: string;
  name: string;
  unit: string;
  currentStock: number;
  minimumStock: number;
  unitCost: number;
  isLowStock: boolean;
  isActive: boolean;
}

export interface CreateCowPayload {
  earTag: string;
  name: string;
  birthDate?: string | null;
}

export interface CreateMilkingPayload {
  cowId: string;
  shift: MilkingShift;
  systemType: MilkingSystemType;
  liters: number;
  notes?: string | null;
}

export const roleLabels: Record<UserRole, string> = {
  Admin: 'Administrador',
  Veterinarian: 'Veterinario',
  Supervisor: 'Supervisor',
  Milker: 'Ordeñador',
};

export const shiftLabels: Record<MilkingShift, string> = {
  Morning: 'Mañana',
  Afternoon: 'Tarde',
  Evening: 'Noche',
};

export const systemTypeLabels: Record<MilkingSystemType, string> = {
  Manual: 'Manual',
  Mechanical: 'Mecánico',
  Automated: 'Automático',
};
