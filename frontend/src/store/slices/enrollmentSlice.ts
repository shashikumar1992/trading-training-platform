import { createSlice, createAsyncThunk } from '@reduxjs/toolkit';
import { Enrollment, ContinueWatching } from '@/types';
import { enrollmentService } from '@/services/enrollment.service';

interface EnrollmentState {
  enrollments: Enrollment[];
  continueWatching: ContinueWatching[];
  isLoading: boolean;
  error: string | null;
}

const initialState: EnrollmentState = {
  enrollments: [],
  continueWatching: [],
  isLoading: false,
  error: null,
};

export const fetchMyEnrollments = createAsyncThunk<Enrollment[]>(
  'enrollments/fetchMyEnrollments',
  async (_, { rejectWithValue }) => {
    try {
      return await enrollmentService.getMyEnrollments();
    } catch (error: unknown) {
      const err = error as { response?: { data?: { message?: string } } };
      return rejectWithValue(err.response?.data?.message || 'Failed to fetch enrollments');
    }
  }
);

export const fetchContinueWatching = createAsyncThunk<ContinueWatching[], number | undefined>(
  'enrollments/fetchContinueWatching',
  async (limit, { rejectWithValue }) => {
    try {
      return await enrollmentService.getContinueWatching(limit);
    } catch (error: unknown) {
      const err = error as { response?: { data?: { message?: string } } };
      return rejectWithValue(err.response?.data?.message || 'Failed to fetch continue watching');
    }
  }
);

export const enrollInCourse = createAsyncThunk<Enrollment, number>(
  'enrollments/enrollInCourse',
  async (courseId, { rejectWithValue }) => {
    try {
      return await enrollmentService.enroll(courseId);
    } catch (error: unknown) {
      const err = error as { response?: { data?: { message?: string } } };
      return rejectWithValue(err.response?.data?.message || 'Failed to enroll');
    }
  }
);

const enrollmentSlice = createSlice({
  name: 'enrollments',
  initialState,
  reducers: {
    clearError: (state) => {
      state.error = null;
    },
  },
  extraReducers: (builder) => {
    builder
      // Fetch enrollments
      .addCase(fetchMyEnrollments.pending, (state) => {
        state.isLoading = true;
        state.error = null;
      })
      .addCase(fetchMyEnrollments.fulfilled, (state, action) => {
        state.isLoading = false;
        state.enrollments = action.payload;
      })
      .addCase(fetchMyEnrollments.rejected, (state, action) => {
        state.isLoading = false;
        state.error = action.payload as string;
      })
      // Fetch continue watching
      .addCase(fetchContinueWatching.fulfilled, (state, action) => {
        state.continueWatching = action.payload;
      })
      // Enroll in course
      .addCase(enrollInCourse.pending, (state) => {
        state.isLoading = true;
      })
      .addCase(enrollInCourse.fulfilled, (state, action) => {
        state.isLoading = false;
        state.enrollments.push(action.payload);
      })
      .addCase(enrollInCourse.rejected, (state, action) => {
        state.isLoading = false;
        state.error = action.payload as string;
      });
  },
});

export const { clearError } = enrollmentSlice.actions;
export default enrollmentSlice.reducer;
