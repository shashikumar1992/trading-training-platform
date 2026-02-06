import { createSlice, createAsyncThunk } from '@reduxjs/toolkit';
import { Course, CourseDetail, PagedResponse } from '@/types';
import { courseService, CourseFilterRequest } from '@/services/course.service';

interface CourseState {
  courses: Course[];
  currentCourse: CourseDetail | null;
  categories: string[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  isLoading: boolean;
  error: string | null;
}

const initialState: CourseState = {
  courses: [],
  currentCourse: null,
  categories: [],
  totalCount: 0,
  pageNumber: 1,
  pageSize: 10,
  isLoading: false,
  error: null,
};

export const fetchCourses = createAsyncThunk<PagedResponse<Course>, CourseFilterRequest>(
  'courses/fetchCourses',
  async (filter, { rejectWithValue }) => {
    try {
      return await courseService.getCourses(filter);
    } catch (error: unknown) {
      const err = error as { response?: { data?: { message?: string } } };
      return rejectWithValue(err.response?.data?.message || 'Failed to fetch courses');
    }
  }
);

export const fetchCourseById = createAsyncThunk<CourseDetail, number>(
  'courses/fetchCourseById',
  async (id, { rejectWithValue }) => {
    try {
      return await courseService.getCourseById(id);
    } catch (error: unknown) {
      const err = error as { response?: { data?: { message?: string } } };
      return rejectWithValue(err.response?.data?.message || 'Failed to fetch course');
    }
  }
);

export const fetchCategories = createAsyncThunk<string[]>(
  'courses/fetchCategories',
  async (_, { rejectWithValue }) => {
    try {
      return await courseService.getCategories();
    } catch (error: unknown) {
      const err = error as { response?: { data?: { message?: string } } };
      return rejectWithValue(err.response?.data?.message || 'Failed to fetch categories');
    }
  }
);

const courseSlice = createSlice({
  name: 'courses',
  initialState,
  reducers: {
    clearCurrentCourse: (state) => {
      state.currentCourse = null;
    },
    clearError: (state) => {
      state.error = null;
    },
  },
  extraReducers: (builder) => {
    builder
      // Fetch courses
      .addCase(fetchCourses.pending, (state) => {
        state.isLoading = true;
        state.error = null;
      })
      .addCase(fetchCourses.fulfilled, (state, action) => {
        state.isLoading = false;
        state.courses = action.payload.items;
        state.totalCount = action.payload.totalCount;
        state.pageNumber = action.payload.pageNumber;
        state.pageSize = action.payload.pageSize;
      })
      .addCase(fetchCourses.rejected, (state, action) => {
        state.isLoading = false;
        state.error = action.payload as string;
      })
      // Fetch course by ID
      .addCase(fetchCourseById.pending, (state) => {
        state.isLoading = true;
        state.error = null;
      })
      .addCase(fetchCourseById.fulfilled, (state, action) => {
        state.isLoading = false;
        state.currentCourse = action.payload;
      })
      .addCase(fetchCourseById.rejected, (state, action) => {
        state.isLoading = false;
        state.error = action.payload as string;
      })
      // Fetch categories
      .addCase(fetchCategories.fulfilled, (state, action) => {
        state.categories = action.payload;
      });
  },
});

export const { clearCurrentCourse, clearError } = courseSlice.actions;
export default courseSlice.reducer;
