import { NavLink, Route, Routes } from 'react-router-dom';
import { ListPage } from './pages/ListPage';
import { NewBookingPage } from './pages/NewBookingPage';
import { BookingDetailPage } from './pages/BookingDetailPage';
import './App.css';

function tabClass({ isActive }: { isActive: boolean }) {
  return `tab${isActive ? ' tab--active' : ''}`;
}

export default function App() {
  return (
    <div className="page">
      <header className="header">
        <h1>Booking Management Service</h1>
      </header>

      <nav className="tabs">
        <NavLink to="/" end className={tabClass}>
          Browse
        </NavLink>
        <NavLink to="/new" className={tabClass}>
          Book new
        </NavLink>
      </nav>

      <Routes>
        <Route path="/" element={<ListPage />} />
        <Route path="/new" element={<NewBookingPage />} />
        <Route path="/view/:id" element={<BookingDetailPage />} />
      </Routes>
    </div>
  );
}
