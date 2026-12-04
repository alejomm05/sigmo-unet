import { api } from './client';
import type {
  Cow,
  CreateCowPayload,
  CreateMilkingPayload,
  Farm,
  MilkingRecord,
  Supply,
} from '../types/domain';

export async function getFarm(): Promise<Farm> {
  const { data } = await api.get<Farm>('/api/farms/current');
  return data;
}

export async function getCows(): Promise<Cow[]> {
  const { data } = await api.get<Cow[]>('/api/cows');
  return data;
}

export async function createCow(payload: CreateCowPayload): Promise<Cow> {
  const { data } = await api.post<Cow>('/api/cows', payload);
  return data;
}

export async function setMilkWithholding(
  cowId: string,
  isWithheld: boolean,
  until?: string,
): Promise<Cow> {
  const { data } = await api.patch<Cow>(`/api/cows/${cowId}/withholding`, {
    isWithheld,
    until: until ?? null,
  });
  return data;
}

export async function getMilkingRecords(): Promise<MilkingRecord[]> {
  const { data } = await api.get<MilkingRecord[]>('/api/milking');
  return data;
}

export async function registerMilking(payload: CreateMilkingPayload): Promise<MilkingRecord> {
  const { data } = await api.post<MilkingRecord>('/api/milking', payload);
  return data;
}

export async function getSupplies(): Promise<Supply[]> {
  const { data } = await api.get<Supply[]>('/api/supplies');
  return data;
}

export async function consumeSupply(supplyId: string, quantity: number): Promise<Supply> {
  const { data } = await api.post<Supply>(`/api/supplies/${supplyId}/consume`, { quantity });
  return data;
}
