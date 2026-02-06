import api from './api';
import { ApiResponse, PagedResponse, Course, CourseDetail, CourseLevel } from '@/types';

export interface CourseFilterRequest {
  search?: string;
  category?: string;
  level?: CourseLevel;
  minPrice?: number;
  maxPrice?: number;
  pageNumber?: number;
  pageSize?: number;
  sortBy?: string;
  sortDescending?: boolean;
}

export interface CreateCourseRequest {
  title: string;
  description?: string;
  thumbnailUrl?: string;
  category?: string;
  level: CourseLevel;
  price: number;
  durationHours: number;
  whatYouWillLearn?: string;
  requirements?: string;
}

export const courseService = {
  getCourses: async (filter: CourseFilterRequest = {}): Promise<PagedResponse<Course>> => {
    const params = new URLSearchParams();
    if (filter.search) params.append('search', filter.search);
    if (filter.category) params.append('category', filter.category);
    if (filter.level !== undefined) params.append('level', filter.level.toString());
    if (filter.minPrice) params.append('minPrice', filter.minPrice.toString());
    if (filter.maxPrice) params.append('maxPrice', filter.maxPrice.toString());
    params.append('pageNumber', (filter.pageNumber || 1).toString());
    params.append('pageSize', (filter.pageSize || 10).toString());
    params.append('sortBy', filter.sortBy || 'CreatedAt');
    params.append('sortDescending', (filter.sortDescending ?? true).toString());

    const response = await api.get<ApiResponse<PagedResponse<Course>>>(`/courses?${params}`);
    return response.data.data!;
  },

  getCourseById: async (id: number): Promise<CourseDetail> => {
    const response = await api.get<ApiResponse<CourseDetail>>(`/courses/${id}`);
    return response.data.data!;
  },

  getCategories: async (): Promise<string[]> => {
    const response = await api.get<ApiResponse<string[]>>('/courses/categories');
    return response.data.data!;
  },

  createCourse: async (data: CreateCourseRequest): Promise<Course> => {
    const response = await api.post<ApiResponse<Course>>('/courses', data);
    return response.data.data!;
  },

  updateCourse: async (id: number, data: Partial<CreateCourseRequest>): Promise<Course> => {
    const response = await api.put<ApiResponse<Course>>(`/courses/${id}`, data);
    return response.data.data!;
  },

  deleteCourse: async (id: number): Promise<void> => {
    await api.delete(`/courses/${id}`);
  },
};
