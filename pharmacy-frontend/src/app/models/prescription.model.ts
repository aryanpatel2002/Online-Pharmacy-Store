export interface Prescription {
  id: number;
  filePath: string;
  originalFileName?: string;
  uploadedAt: string;
  status: string;
  userId: number;
  verifiedBy?: string;
  user?: {
    id: number;
    userName: string;
    email: string;
  };
}
