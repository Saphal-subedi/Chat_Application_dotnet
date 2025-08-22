// ===== GLOBAL VARIABLES =====
let currentUser = null;
let currentChat = null;
let signalRConnection = null;

// ===== UTILITY FUNCTIONS =====
function showLoading() {
    document.getElementById('loading-spinner').classList.remove('d-none');
}

function hideLoading() {
    document.getElementById('loading-spinner').classList.add('d-none');
}

function formatTime(date) {
    const now = new Date();
    const messageDate = new Date(date);
    const diffInHours = (now - messageDate) / (1000 * 60 * 60);
    
    if (diffInHours < 24) {
        return messageDate.toLocaleTimeString('en-US', { 
            hour: '2-digit', 
            minute: '2-digit' 
        });
    } else if (diffInHours < 48) {
        return 'Yesterday';
    } else {
        return messageDate.toLocaleDateString('en-US', { 
            month: 'short', 
            day: 'numeric' 
        });
    }
}

function formatRelativeTime(date) {
    const now = new Date();
    const messageDate = new Date(date);
    const diffInMinutes = Math.floor((now - messageDate) / (1000 * 60));
    
    if (diffInMinutes < 1) return 'Just now';
    if (diffInMinutes < 60) return `${diffInMinutes}m ago`;
    if (diffInMinutes < 1440) return `${Math.floor(diffInMinutes / 60)}h ago`;
    return `${Math.floor(diffInMinutes / 1440)}d ago`;
}

function generateAvatar(text) {
    return text.charAt(0).toUpperCase();
}

function generateRandomId() {
    return Math.random().toString(36).substr(2, 9);
}

// ===== PASSWORD TOGGLE FUNCTION =====
function initializePasswordToggles() {
    // Use event delegation for better reliability
    document.addEventListener('click', function(e) {
        if (e.target.closest('.password-toggle')) {
            e.preventDefault();
            e.stopPropagation();
            
            const toggle = e.target.closest('.password-toggle');
            const formGroup = toggle.closest('.form-floating');
            const passwordField = formGroup ? formGroup.querySelector('input[type="password"], input[type="text"]') : null;
            
            if (!passwordField) return;
            
            // Toggle password visibility
            const newType = passwordField.type === 'password' ? 'text' : 'password';
            passwordField.type = newType;
            
            // Update the icon
            const icon = toggle.querySelector('i');
            if (icon) {
                icon.className = newType === 'password' ? 'bi bi-eye' : 'bi bi-eye-slash';
            }
        }
    });
}

// ===== AUTHENTICATION FUNCTIONS =====
function initializeAuth() {
    // Login form handling
    const loginForm = document.getElementById('loginForm');
    if (loginForm) {
        loginForm.addEventListener('submit', handleLogin);
    }

    // Register form handling
    const registerForm = document.getElementById('registerForm');
    if (registerForm) {
        registerForm.addEventListener('submit', handleRegister);
    }

    // OTP form handling
    const otpForm = document.getElementById('otpForm');
    if (otpForm) {
        otpForm.addEventListener('submit', handleOtpVerification);
        initializeOtpInput();
    }

    // Forgot password form handling
    const forgotPasswordForm = document.getElementById('forgotPasswordForm');
    if (forgotPasswordForm) {
        forgotPasswordForm.addEventListener('submit', handleForgotPassword);
    }

    // Initialize password toggles
    initializePasswordToggles();
}

function handleLogin(e) {
    e.preventDefault();
    const formData = new FormData(e.target);
    const email = formData.get('email');
    const password = formData.get('password');

    if (!email || !password) {
        toastr.error('Please fill in all fields');
        return;
    }

    showLoading();
    
    // Simulate API call
    setTimeout(() => {
        hideLoading();
        // For demo purposes, always succeed
        currentUser = {
            id: generateRandomId(),
            username: email.split('@')[0],
            email: email,
            avatar: generateAvatar(email.split('@')[0])
        };
        
        localStorage.setItem('currentUser', JSON.stringify(currentUser));
        console.log('Login successful, redirecting to dashboard...');
        window.location.href = '/Dashboard';
    }, 1500);
}

function handleRegister(e) {
    e.preventDefault();
    const formData = new FormData(e.target);
    const username = formData.get('username');
    const email = formData.get('email');
    const password = formData.get('password');
    const confirmPassword = formData.get('confirmPassword');

    if (!username || !email || !password || !confirmPassword) {
        toastr.error('Please fill in all fields');
        return;
    }

    if (password !== confirmPassword) {
        toastr.error('Passwords do not match');
        return;
    }

    if (password.length < 6) {
        toastr.error('Password must be at least 6 characters long');
        return;
    }

    showLoading();
    
    // Simulate API call
    setTimeout(() => {
        hideLoading();
        toastr.success('Registration successful! Please verify your email.');
        window.location.href = '/Auth/VerifyOtp';
    }, 1500);
}

function handleOtpVerification(e) {
    e.preventDefault();
    
    // Get OTP from hidden field
    const hiddenOtpField = document.getElementById('otp');
    const otp = hiddenOtpField ? hiddenOtpField.value : '';

    // Also collect from individual inputs as fallback
    const otpInputs = document.querySelectorAll('.otp-input');
    let otpFromInputs = '';
    otpInputs.forEach(input => {
        otpFromInputs += input.value;
    });

    // Use either hidden field or collected from inputs
    const finalOtp = otp || otpFromInputs;
    
    console.log('OTP Verification - Hidden field:', otp);
    console.log('OTP Verification - From inputs:', otpFromInputs);
    console.log('OTP Verification - Final OTP:', finalOtp);
    console.log('OTP Verification - Length:', finalOtp.length);

    if (!finalOtp || finalOtp.length !== 6) {
        toastr.error('Please enter a valid 6-digit OTP');
        return;
    }

    showLoading();
    
    // Simulate API call
    setTimeout(() => {
        hideLoading();
        toastr.success('OTP verified successfully!');
        window.location.href = '/Dashboard';
    }, 1500);
}

function handleForgotPassword(e) {
    e.preventDefault();
    const formData = new FormData(e.target);
    const email = formData.get('email');

    if (!email) {
        toastr.error('Please enter your email address');
        return;
    }

    showLoading();
    
    // Simulate API call
    setTimeout(() => {
        hideLoading();
        toastr.success('Password reset link has been sent to your email');
        window.location.href = '/Auth/Login';
    }, 1500);
}

function initializeOtpInput() {
    const otpInputs = document.querySelectorAll('.otp-input');
    const hiddenOtpField = document.getElementById('otp');
    
    console.log('OTP Input initialization - Found inputs:', otpInputs.length);
    console.log('OTP Input initialization - Hidden field:', hiddenOtpField);
    
    function updateHiddenOtp() {
        let otp = '';
        otpInputs.forEach(input => {
            otp += input.value;
        });
        if (hiddenOtpField) {
            hiddenOtpField.value = otp;
            console.log('Updated hidden OTP field:', otp);
        }
    }
    
    otpInputs.forEach((input, index) => {
        // Clear any existing value
        input.value = '';
        
        input.addEventListener('input', function(e) {
            // Only allow numbers
            this.value = this.value.replace(/\D/g, '');
            
            if (this.value.length === 1) {
                if (index < otpInputs.length - 1) {
                    otpInputs[index + 1].focus();
                }
            }
            
            // Update hidden field
            updateHiddenOtp();
        });

        input.addEventListener('keydown', function(e) {
            if (e.key === 'Backspace' && this.value.length === 0) {
                if (index > 0) {
                    otpInputs[index - 1].focus();
                }
            }
        });

        // Handle paste event
        input.addEventListener('paste', function(e) {
            e.preventDefault();
            const pastedData = e.clipboardData.getData('text');
            const otpDigits = pastedData.replace(/\D/g, '').slice(0, 6);
            
            otpInputs.forEach((input, index) => {
                input.value = otpDigits[index] || '';
            });
            
            // Update hidden field
            updateHiddenOtp();
            
            // Focus the last filled input or the first empty one
            const lastFilledIndex = Math.min(otpDigits.length - 1, otpInputs.length - 1);
            if (lastFilledIndex >= 0) {
                otpInputs[lastFilledIndex].focus();
            }
        });
    });

    // Focus the first input
    if (otpInputs.length > 0) {
        otpInputs[0].focus();
    }
}

// ===== DASHBOARD FUNCTIONS =====
function initializeDashboard() {
    // Load current user
    const userData = localStorage.getItem('currentUser');
    console.log('Dashboard initialization - userData:', userData);
    
    if (userData) {
        currentUser = JSON.parse(userData);
        console.log('Current user loaded:', currentUser);
    } else {
        console.log('No user data found, redirecting to login');
        window.location.href = '/Auth/Login';
        return;
    }

    // Initialize navigation
    initializeNavigation();
    
    // Initialize current page
    const currentPath = window.location.pathname;
    
    if (currentPath.includes('/Auth/')) {
        console.log('Initializing Auth pages');
        initializeAuth();
    } else if (currentPath.includes('/Dashboard/') || currentPath === '/Dashboard') {
        console.log('Initializing Dashboard pages');
        initializeDashboard();
    } else {
        console.log('No specific initialization for path:', currentPath);
    }
}

function initializeNavigation() {
    // Mobile menu toggle
    const menuToggle = document.getElementById('menuToggle');
    const sidebar = document.querySelector('.dashboard-sidebar');
    
    if (menuToggle && sidebar) {
        menuToggle.addEventListener('click', function() {
            sidebar.classList.toggle('show');
        });
    }

    // Close sidebar when clicking outside
    document.addEventListener('click', function(e) {
        if (sidebar && !sidebar.contains(e.target) && !menuToggle.contains(e.target)) {
            sidebar.classList.remove('show');
        }
    });

    // Active navigation highlighting
    const currentPath = window.location.pathname;
    const navLinks = document.querySelectorAll('.nav-link');
    
    navLinks.forEach(link => {
        if (link.getAttribute('href') === currentPath) {
            link.classList.add('active');
        }
    });

    // Logout functionality
    const logoutBtn = document.getElementById('logoutBtn');
    if (logoutBtn) {
        logoutBtn.addEventListener('click', handleLogout);
    }
}

function initializePage(pageName) {
    switch (pageName) {
        case 'Index':
            initializeDashboardHome();
            break;
        case 'Chat':
            initializeChat();
            break;
        case 'Friends':
            initializeFriends();
            break;
        case 'Profile':
            initializeProfile();
            break;
        case 'Settings':
            initializeSettings();
            break;
    }
}

function initializeDashboardHome() {
    // Load dashboard statistics
    loadDashboardStats();
}

function initializeChat() {
    // Load chat list
    loadChatList();
    
    // Initialize chat functionality
    initializeChatFunctionality();
}

function initializeFriends() {
    // Load friends list
    loadFriendsList();
    
    // Initialize friend requests
    loadFriendRequests();
}

function initializeProfile() {
    // Load user profile
    loadUserProfile();
}

function initializeSettings() {
    // Initialize settings tabs
    initializeSettingsTabs();
}

// ===== CHAT FUNCTIONS =====
function loadChatList() {
    // Dummy chat data
    const chats = [
        {
            id: '1',
            username: 'John Doe',
            avatar: 'J',
            lastMessage: 'Hey, how are you?',
            lastMessageTime: new Date(Date.now() - 1000 * 60 * 30),
            unreadCount: 2,
            isOnline: true
        },
        {
            id: '2',
            username: 'Jane Smith',
            avatar: 'J',
            lastMessage: 'See you tomorrow!',
            lastMessageTime: new Date(Date.now() - 1000 * 60 * 60 * 2),
            unreadCount: 0,
            isOnline: false
        },
        {
            id: '3',
            username: 'Mike Johnson',
            avatar: 'M',
            lastMessage: 'Thanks for the help!',
            lastMessageTime: new Date(Date.now() - 1000 * 60 * 60 * 24),
            unreadCount: 1,
            isOnline: true
        }
    ];

    const chatList = document.getElementById('chatList');
    if (chatList) {
        chatList.innerHTML = chats.map(chat => `
            <div class="chat-item" data-chat-id="${chat.id}" onclick="selectChat('${chat.id}')">
                <div class="chat-avatar ${chat.isOnline ? 'online' : ''}">
                    ${chat.avatar}
                </div>
                <div class="chat-info">
                    <div class="chat-name">${chat.username}</div>
                    <div class="chat-preview">${chat.lastMessage}</div>
                </div>
                <div class="chat-meta">
                    <div class="chat-time">${formatTime(chat.lastMessageTime)}</div>
                    ${chat.unreadCount > 0 ? `<div class="chat-badge">${chat.unreadCount}</div>` : ''}
                </div>
            </div>
        `).join('');
    }
}

function selectChat(chatId) {
    // Remove active class from all chat items
    document.querySelectorAll('.chat-item').forEach(item => {
        item.classList.remove('active');
    });

    // Add active class to selected chat
    const selectedItem = document.querySelector(`[data-chat-id="${chatId}"]`);
    if (selectedItem) {
        selectedItem.classList.add('active');
    }

    // Load chat messages
    loadChatMessages(chatId);
    
    // Show chat on mobile
    const chatSidebar = document.querySelector('.chat-sidebar');
    if (chatSidebar && window.innerWidth <= 1023) {
        chatSidebar.classList.remove('show');
    }
}

function loadChatMessages(chatId) {
    // Dummy message data
    const messages = [
        {
            id: '1',
            senderId: 'other',
            senderUsername: 'John Doe',
            senderAvatar: 'J',
            body: 'Hey, how are you doing?',
            sentAt: new Date(Date.now() - 1000 * 60 * 60),
            isOwnMessage: false
        },
        {
            id: '2',
            senderId: 'me',
            senderUsername: 'Me',
            senderAvatar: 'M',
            body: 'I\'m doing great! How about you?',
            sentAt: new Date(Date.now() - 1000 * 60 * 45),
            isOwnMessage: true
        },
        {
            id: '3',
            senderId: 'other',
            senderUsername: 'John Doe',
            senderAvatar: 'J',
            body: 'Pretty good! Want to grab coffee later?',
            sentAt: new Date(Date.now() - 1000 * 60 * 30),
            isOwnMessage: false
        }
    ];

    const messagesContainer = document.getElementById('chatMessages');
    if (messagesContainer) {
        messagesContainer.innerHTML = messages.map(message => `
            <div class="message ${message.isOwnMessage ? 'own' : ''}">
                <div class="message-avatar">
                    ${message.senderAvatar}
                </div>
                <div class="message-content">
                    <div class="message-text">${message.body}</div>
                    <div class="message-time">${formatTime(message.sentAt)}</div>
                </div>
            </div>
        `).join('');
        
        // Scroll to bottom
        messagesContainer.scrollTop = messagesContainer.scrollHeight;
    }

    // Update chat header
    updateChatHeader(chatId);
}

function updateChatHeader(chatId) {
    const chatHeader = document.getElementById('chatHeader');
    if (chatHeader) {
        chatHeader.innerHTML = `
            <div class="chat-header-info">
                <div class="chat-avatar online">
                    J
                </div>
                <div>
                    <div class="chat-name">John Doe</div>
                    <small class="text-muted">Online</small>
                </div>
            </div>
            <div class="chat-header-actions">
                <button class="btn btn-sm btn-outline-secondary" onclick="toggleChatSidebar()">
                    <i class="bi bi-three-dots"></i>
                </button>
            </div>
        `;
    }
}

function initializeChatFunctionality() {
    // Send message functionality
    const sendForm = document.getElementById('sendMessageForm');
    if (sendForm) {
        sendForm.addEventListener('submit', handleSendMessage);
    }

    // Chat search functionality
    const chatSearch = document.getElementById('chatSearch');
    if (chatSearch) {
        chatSearch.addEventListener('input', handleChatSearch);
    }
}

function handleSendMessage(e) {
    e.preventDefault();
    const formData = new FormData(e.target);
    const message = formData.get('message');

    if (!message.trim()) {
        return;
    }

    // Add message to chat
    const messagesContainer = document.getElementById('chatMessages');
    if (messagesContainer) {
        const messageHtml = `
            <div class="message own">
                <div class="message-avatar">
                    ${currentUser.avatar}
                </div>
                <div class="message-content">
                    <div class="message-text">${message}</div>
                    <div class="message-time">${formatTime(new Date())}</div>
                </div>
            </div>
        `;
        messagesContainer.insertAdjacentHTML('beforeend', messageHtml);
        messagesContainer.scrollTop = messagesContainer.scrollHeight;
    }

    // Clear input
    e.target.reset();
}

function handleChatSearch(e) {
    const searchTerm = e.target.value.toLowerCase();
    const chatItems = document.querySelectorAll('.chat-item');
    
    chatItems.forEach(item => {
        const chatName = item.querySelector('.chat-name').textContent.toLowerCase();
        if (chatName.includes(searchTerm)) {
            item.style.display = 'flex';
        } else {
            item.style.display = 'none';
        }
    });
}

function toggleChatSidebar() {
    const chatSidebar = document.querySelector('.chat-sidebar');
    if (chatSidebar) {
        chatSidebar.classList.toggle('show');
    }
}

// ===== FRIENDS FUNCTIONS =====
function loadFriendsList() {
    // Dummy friends data
    const friends = [
        {
            id: '1',
            username: 'John Doe',
            email: 'john@example.com',
            avatar: 'J',
            isOnline: true,
            lastSeen: null
        },
        {
            id: '2',
            username: 'Jane Smith',
            email: 'jane@example.com',
            avatar: 'J',
            isOnline: false,
            lastSeen: new Date(Date.now() - 1000 * 60 * 30)
        },
        {
            id: '3',
            username: 'Mike Johnson',
            email: 'mike@example.com',
            avatar: 'M',
            isOnline: true,
            lastSeen: null
        }
    ];

    const friendsList = document.getElementById('friendsList');
    if (friendsList) {
        friendsList.innerHTML = friends.map(friend => `
            <div class="friend-card">
                <div class="chat-avatar ${friend.isOnline ? 'online' : ''}">
                    ${friend.avatar}
                </div>
                <div class="chat-info">
                    <div class="chat-name">${friend.username}</div>
                    <div class="chat-preview">${friend.email}</div>
                </div>
                <div class="friend-actions">
                    <button class="btn btn-sm btn-primary" onclick="startChat('${friend.id}')">
                        <i class="bi bi-chat"></i> Chat
                    </button>
                    <button class="btn btn-sm btn-outline-danger" onclick="removeFriend('${friend.id}')">
                        <i class="bi bi-person-x"></i>
                    </button>
                </div>
            </div>
        `).join('');
    }
}

function loadFriendRequests() {
    // Dummy friend requests data
    const requests = [
        {
            id: '1',
            senderId: '4',
            senderUsername: 'Alice Brown',
            senderEmail: 'alice@example.com',
            senderAvatar: 'A',
            sentAt: new Date(Date.now() - 1000 * 60 * 60 * 2)
        },
        {
            id: '2',
            senderId: '5',
            senderUsername: 'Bob Wilson',
            senderEmail: 'bob@example.com',
            senderAvatar: 'B',
            sentAt: new Date(Date.now() - 1000 * 60 * 60 * 24)
        }
    ];

    const requestsList = document.getElementById('friendRequestsList');
    if (requestsList) {
        requestsList.innerHTML = requests.map(request => `
            <div class="friend-card">
                <div class="chat-avatar">
                    ${request.senderAvatar}
                </div>
                <div class="chat-info">
                    <div class="chat-name">${request.senderUsername}</div>
                    <div class="chat-preview">${request.senderEmail}</div>
                    <small class="text-muted">${formatRelativeTime(request.sentAt)}</small>
                </div>
                <div class="friend-actions">
                    <button class="btn btn-sm btn-success" onclick="acceptFriendRequest('${request.id}')">
                        <i class="bi bi-check"></i> Accept
                    </button>
                    <button class="btn btn-sm btn-danger" onclick="rejectFriendRequest('${request.id}')">
                        <i class="bi bi-x"></i> Reject
                    </button>
                </div>
            </div>
        `).join('');
    }
}

function startChat(friendId) {
    window.location.href = `/Dashboard/Chat?friend=${friendId}`;
}

function removeFriend(friendId) {
    Swal.fire({
        title: 'Remove Friend?',
        text: 'Are you sure you want to remove this friend?',
        icon: 'warning',
        showCancelButton: true,
        confirmButtonText: 'Yes, remove',
        cancelButtonText: 'Cancel'
    }).then((result) => {
        if (result.isConfirmed) {
            // TODO: Implement actual friend removal
            toastr.success('Friend removed successfully');
            loadFriendsList(); // Reload the list
        }
    });
}

function acceptFriendRequest(requestId) {
    // TODO: Implement actual friend request acceptance
    toastr.success('Friend request accepted');
    loadFriendRequests(); // Reload the list
    loadFriendsList(); // Reload friends list
}

function rejectFriendRequest(requestId) {
    Swal.fire({
        title: 'Reject Request?',
        text: 'Are you sure you want to reject this friend request?',
        icon: 'warning',
        showCancelButton: true,
        confirmButtonText: 'Yes, reject',
        cancelButtonText: 'Cancel'
    }).then((result) => {
        if (result.isConfirmed) {
            // TODO: Implement actual friend request rejection
            toastr.success('Friend request rejected');
            loadFriendRequests(); // Reload the list
        }
    });
}

// ===== PROFILE FUNCTIONS =====
function loadUserProfile() {
    if (!currentUser) return;

    const profileContainer = document.getElementById('profileContainer');
    if (profileContainer) {
        profileContainer.innerHTML = `
            <div class="profile-header">
                <div class="profile-avatar">
                    ${currentUser.avatar}
                </div>
                <h2>${currentUser.username}</h2>
                <p>${currentUser.email}</p>
            </div>
            <div class="profile-info">
                <div class="profile-section">
                    <h4>Account Information</h4>
                    <div class="row">
                        <div class="col-md-6">
                            <p><strong>Username:</strong> ${currentUser.username}</p>
                            <p><strong>Email:</strong> ${currentUser.email}</p>
                            <p><strong>Member since:</strong> ${new Date().toLocaleDateString()}</p>
                        </div>
                        <div class="col-md-6">
                            <p><strong>Status:</strong> <span class="badge bg-success">Online</span></p>
                            <p><strong>Friends:</strong> 15</p>
                            <p><strong>Messages:</strong> 1,234</p>
                        </div>
                    </div>
                </div>
                <div class="profile-section">
                    <h4>Actions</h4>
                    <button class="btn btn-primary me-2" onclick="editProfile()">
                        <i class="bi bi-pencil"></i> Edit Profile
                    </button>
                    <button class="btn btn-outline-secondary me-2" onclick="changePassword()">
                        <i class="bi bi-key"></i> Change Password
                    </button>
                    <button class="btn btn-outline-danger" onclick="deleteAccount()">
                        <i class="bi bi-trash"></i> Delete Account
                    </button>
                </div>
            </div>
        `;
    }
}

function editProfile() {
    Swal.fire({
        title: 'Edit Profile',
        html: `
            <input id="swal-username" class="swal2-input" placeholder="Username" value="${currentUser.username}">
            <input id="swal-email" class="swal2-input" placeholder="Email" value="${currentUser.email}">
        `,
        showCancelButton: true,
        confirmButtonText: 'Save Changes',
        cancelButtonText: 'Cancel',
        preConfirm: () => {
            return {
                username: document.getElementById('swal-username').value,
                email: document.getElementById('swal-email').value
            };
        }
    }).then((result) => {
        if (result.isConfirmed) {
            // TODO: Implement actual profile update
            toastr.success('Profile updated successfully');
            loadUserProfile(); // Reload profile
        }
    });
}

function changePassword() {
    Swal.fire({
        title: 'Change Password',
        html: `
            <input id="swal-current-password" class="swal2-input" type="password" placeholder="Current Password">
            <input id="swal-new-password" class="swal2-input" type="password" placeholder="New Password">
            <input id="swal-confirm-password" class="swal2-input" type="password" placeholder="Confirm New Password">
        `,
        showCancelButton: true,
        confirmButtonText: 'Change Password',
        cancelButtonText: 'Cancel',
        preConfirm: () => {
            const currentPassword = document.getElementById('swal-current-password').value;
            const newPassword = document.getElementById('swal-new-password').value;
            const confirmPassword = document.getElementById('swal-confirm-password').value;
            
            if (!currentPassword || !newPassword || !confirmPassword) {
                Swal.showValidationMessage('Please fill in all fields');
                return false;
            }
            
            if (newPassword !== confirmPassword) {
                Swal.showValidationMessage('New passwords do not match');
                return false;
            }
            
            return { currentPassword, newPassword };
        }
    }).then((result) => {
        if (result.isConfirmed) {
            // TODO: Implement actual password change
            toastr.success('Password changed successfully');
        }
    });
}

function deleteAccount() {
    Swal.fire({
        title: 'Delete Account?',
        text: 'This action cannot be undone. All your data will be permanently deleted.',
        icon: 'warning',
        showCancelButton: true,
        confirmButtonText: 'Yes, delete my account',
        cancelButtonText: 'Cancel',
        confirmButtonColor: '#d33'
    }).then((result) => {
        if (result.isConfirmed) {
            // TODO: Implement actual account deletion
            localStorage.removeItem('currentUser');
            toastr.success('Account deleted successfully');
            window.location.href = '/Auth/Login';
        }
    });
}

// ===== SETTINGS FUNCTIONS =====
function initializeSettingsTabs() {
    const settingsTabs = document.querySelectorAll('.settings-tab');
    const settingsContents = document.querySelectorAll('.settings-content');
    
    settingsTabs.forEach(tab => {
        tab.addEventListener('click', function() {
            const target = this.getAttribute('data-target');
            
            // Remove active class from all tabs and contents
            settingsTabs.forEach(t => t.classList.remove('active'));
            settingsContents.forEach(c => c.style.display = 'none');
            
            // Add active class to clicked tab
            this.classList.add('active');
            
            // Show target content
            const targetContent = document.getElementById(target);
            if (targetContent) {
                targetContent.style.display = 'block';
            }
        });
    });
    
    // Show first tab by default
    if (settingsTabs.length > 0) {
        settingsTabs[0].click();
    }
}

// ===== DASHBOARD STATISTICS =====
function loadDashboardStats() {
    // Dummy statistics
    const stats = {
        totalFriends: 15,
        onlineFriends: 8,
        totalMessages: 1234,
        unreadMessages: 5
    };

    const statsContainer = document.getElementById('dashboardStats');
    if (statsContainer) {
        statsContainer.innerHTML = `
            <div class="row">
                <div class="col-md-3 mb-4">
                    <div class="card bg-primary text-white">
                        <div class="card-body">
                            <div class="d-flex justify-content-between">
                                <div>
                                    <h4>${stats.totalFriends}</h4>
                                    <p class="mb-0">Total Friends</p>
                                </div>
                                <div class="align-self-center">
                                    <i class="bi bi-people-fill fs-1"></i>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="col-md-3 mb-4">
                    <div class="card bg-success text-white">
                        <div class="card-body">
                            <div class="d-flex justify-content-between">
                                <div>
                                    <h4>${stats.onlineFriends}</h4>
                                    <p class="mb-0">Online Friends</p>
                                </div>
                                <div class="align-self-center">
                                    <i class="bi bi-circle-fill fs-1"></i>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="col-md-3 mb-4">
                    <div class="card bg-info text-white">
                        <div class="card-body">
                            <div class="d-flex justify-content-between">
                                <div>
                                    <h4>${stats.totalMessages}</h4>
                                    <p class="mb-0">Total Messages</p>
                                </div>
                                <div class="align-self-center">
                                    <i class="bi bi-chat-fill fs-1"></i>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="col-md-3 mb-4">
                    <div class="card bg-warning text-white">
                        <div class="card-body">
                            <div class="d-flex justify-content-between">
                                <div>
                                    <h4>${stats.unreadMessages}</h4>
                                    <p class="mb-0">Unread Messages</p>
                                </div>
                                <div class="align-self-center">
                                    <i class="bi bi-envelope-fill fs-1"></i>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        `;
    }
}

// ===== LOGOUT FUNCTION =====
function handleLogout() {
    Swal.fire({
        title: 'Logout?',
        text: 'Are you sure you want to logout?',
        icon: 'question',
        showCancelButton: true,
        confirmButtonText: 'Yes, logout',
        cancelButtonText: 'Cancel'
    }).then((result) => {
        if (result.isConfirmed) {
            localStorage.removeItem('currentUser');
            window.location.href = '/Auth/Login';
        }
    });
}

// ===== DOCUMENT READY =====
document.addEventListener('DOMContentLoaded', function() {
    console.log('Document ready - Current path:', window.location.pathname);
    
    // Initialize based on current page
    const currentPath = window.location.pathname;
    
    if (currentPath.includes('/Auth/')) {
        console.log('Initializing Auth pages');
        initializeAuth();
    } else if (currentPath.includes('/Dashboard/') || currentPath === '/Dashboard') {
        console.log('Initializing Dashboard pages');
        initializeDashboard();
    } else if (currentPath === '/' || currentPath === '/Home') {
        console.log('Initializing Home page');
        initializeHomePage();
    } else {
        console.log('No specific initialization for path:', currentPath);
    }
});

// ===== HOME PAGE FUNCTIONS =====
function initializeHomePage() {
    // Animate counter numbers
    animateCounters();
    
    // Add some fun interactions
    addFunInteractions();
}

function animateCounters() {
    const counters = document.querySelectorAll('.stat-number');
    
    counters.forEach(counter => {
        const target = parseInt(counter.getAttribute('data-target'));
        const duration = 2000; // 2 seconds
        const step = target / (duration / 16); // 60fps
        let current = 0;
        
        const timer = setInterval(() => {
            current += step;
            if (current >= target) {
                current = target;
                clearInterval(timer);
            }
            counter.textContent = Math.floor(current).toLocaleString();
        }, 16);
    });
}

function addFunInteractions() {
    // Add click effects to bananas
    const bananas = document.querySelectorAll('.banana');
    bananas.forEach(banana => {
        banana.addEventListener('click', function() {
            this.style.transform = 'scale(1.5) rotate(360deg)';
            this.style.opacity = '1';
            setTimeout(() => {
                this.style.transform = '';
                this.style.opacity = '0.3';
            }, 500);
        });
    });
    
    // Add hover effects to feature cards
    const featureCards = document.querySelectorAll('.feature-card');
    featureCards.forEach(card => {
        card.addEventListener('mouseenter', function() {
            this.style.transform = 'translateY(-10px) scale(1.02)';
        });
        
        card.addEventListener('mouseleave', function() {
            this.style.transform = 'translateY(0) scale(1)';
        });
    });
    
    // Add hover effects to buttons
    const heroButtons = document.querySelectorAll('.hero-btn');
    heroButtons.forEach(button => {
        button.addEventListener('mouseenter', function() {
            this.style.transform = 'translateY(-3px) scale(1.05)';
        });
        
        button.addEventListener('mouseleave', function() {
            this.style.transform = 'translateY(0) scale(1)';
        });
    });
} 