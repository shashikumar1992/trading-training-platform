import api from './api';
import { ApiResponse, Enrollment, UserProgress, ContinueWatching } from '@/types';

export interface UpdateProgressRequest {
  lessonId: number;
  positionSeconds: number;
  markComplete: boolean;
}

export const enrollmentService = {
  enroll: async (courseId: number): Promise<Enrollment> => {
    const response = await api.post<ApiResponse<Enrollment>>('/enrollments', { courseId });
    return response.data.data!;
  },

  getMyEnrollments: async (): Promise<Enrollment[]> => {
    const response = await api.get<ApiResponse<Enrollment[]>>('/enrollments/my-courses');
    return response.data.data!;
  },

  getCourseProgress: async (courseId: number): Promise<UserProgress[]> => {
    const response = await api.get<ApiResponse<UserProgress[]>>(`/enrollments/${courseId}/progress`);
    return response.data.data!;
  },

  updateProgress: async (data: UpdateProgressRequest): Promise<UserProgress> => {
    const response = await api.post<ApiResponse<UserProgress>>('/enrollments/progress', data);
    return response.data.data!;
  },

  getContinueWatching: async (limit: number = 5): Promise<ContinueWatching[]> => {
    const response = await api.get<ApiResponse<ContinueWatching[]>>(`/enrollments/continue-watching?limit=${limit}`);
    return response.data.data!;
  },

  isEnrolled: async (courseId: number): Promise<boolean> => {
    const response = await api.get<ApiResponse<boolean>>(`/enrollments/${courseId}/is-enrolled`);
    return response.data.data!;
  },
};
