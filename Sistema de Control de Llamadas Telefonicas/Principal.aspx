<%@ Page Title="" Language="C#" MasterPageFile="~/Master_Page.Master" AutoEventWireup="true" CodeBehind="Principal.aspx.cs" Inherits="Sistema_de_Control_de_Llamadas_Telefonicas.Formulario_web1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="css/Principal_Content.css" rel="stylesheet" />
   
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
      <!-- Hero Section -->
    <section class="hero">
        <div class="floating-element">📡</div>
        <div class="floating-element">🌐</div>
        <div class="floating-element">📞</div>
        
        <div class="container">
            <div class="hero-content">
                <h1>M&I Network</h1>
                <p class="hero-subtitle">Conectando el futuro con soluciones de comunicación avanzadas</p>
                <a href="#contact" class="cta-button">Contáctanos Ahora</a>
            </div>
        </div>
    </section>

    <!-- Services Section -->
    <section class="services" id="services">
        <div class="container">
            <h2 class="section-title fade-in">Nuestros Servicios</h2>
            <div class="services-grid">
                <div class="service-card fade-in">
                    <div class="service-icon">📡</div>
                    <h3>Redes de Telecomunicaciones</h3>
                    <p>Implementamos infraestructuras de red robustas y escalables que garantizan comunicaciones confiables para empresas de todos los tamaños.</p>
                </div>
                <div class="service-card fade-in">
                    <div class="service-icon">☁️</div>
                    <h3>Servicios en la Nube</h3>
                    <p>Migración y gestión de servicios cloud con alta disponibilidad, seguridad avanzada y respaldo 24/7 para tu tranquilidad.</p>
                </div>
                <div class="service-card fade-in">
                    <div class="service-icon">🔒</div>
                    <h3>Seguridad de Redes</h3>
                    <p>Protección integral contra amenazas cibernéticas con sistemas de monitoreo avanzado y protocolos de seguridad de última generación.</p>
                </div>
                <div class="service-card fade-in">
                    <div class="service-icon">📞</div>
                    <h3>VoIP y Telefonía</h3>
                    <p>Sistemas de comunicación unificada que optimizan costos y mejoran la productividad con tecnología VoIP de vanguardia.</p>
                </div>
                <div class="service-card fade-in">
                    <div class="service-icon">🛠️</div>
                    <h3>Soporte Técnico 24/7</h3>
                    <p>Equipo de expertos disponible las 24 horas para resolver cualquier incidencia y mantener tu negocio siempre conectado.</p>
                </div>
                <div class="service-card fade-in">
                    <div class="service-icon">📊</div>
                    <h3>Consultoría IT</h3>
                    <p>Análisis y optimización de tu infraestructura tecnológica para maximizar el rendimiento y reducir costos operativos.</p>
                </div>
            </div>
        </div>
    </section>

    <!-- About Section -->
    <section class="about" id="about">
        <div class="container">
            <div class="about-content">
                <div class="about-text fade-in">
                    <h2>¿Por qué elegir M&I Network?</h2>
                    <p>Con más de una década de experiencia en el sector de las telecomunicaciones, M&I Network se ha consolidado como líder en soluciones de comunicación empresarial.</p>
                    <p>Nuestro compromiso con la innovación y la excelencia nos permite ofrecer servicios de alta calidad que impulsan el crecimiento de nuestros clientes.</p>
                    <p>Desde pequeñas empresas hasta grandes corporaciones, adaptamos nuestras soluciones a las necesidades específicas de cada cliente, garantizando resultados excepcionales.</p>
                </div>
                <div class="stats fade-in">
                    <div class="stat-item">
                        <span class="stat-number" data-count="500">0</span>
                        <span class="stat-label">Clientes Satisfechos</span>
                    </div>
                    <div class="stat-item">
                        <span class="stat-number" data-count="15">0</span>
                        <span class="stat-label">Años de Experiencia</span>
                    </div>
                    <div class="stat-item">
                        <span class="stat-number" data-count="99">0</span>
                        <span class="stat-label">% Disponibilidad</span>
                    </div>
                    <div class="stat-item">
                        <span class="stat-number" data-count="24">0</span>
                        <span class="stat-label">Soporte 24/7</span>
                    </div>
                </div>
            </div>
        </div>
    </section>

    <!-- Contact Section -->
    <section class="contact" id="contact">
        <div class="container">
            <div class="contact-grid">
                <div class="contact-info fade-in">
                    <h2>Conectemos tu Futuro</h2>
                    <div class="contact-item">
                        <div class="contact-icon">📍</div>
                        <div>
                            <strong>Dirección:</strong><br>
                            Av. Tecnología 123, San José, Costa Rica
                        </div>
                    </div>
                    <div class="contact-item">
                        <div class="contact-icon">📞</div>
                        <div>
                            <strong>Teléfono:</strong><br>
                            +506 2200-3300
                        </div>
                    </div>
                    <div class="contact-item">
                        <div class="contact-icon">✉️</div>
                        <div>
                            <strong>Email:</strong><br>
                            info@minetwork.co.cr
                        </div>
                    </div>
                    <div class="contact-item">
                        <div class="contact-icon">🕒</div>
                        <div>
                            <strong>Horario:</strong><br>
                            Lun - Vie: 8:00 AM - 6:00 PM<br>
                            Soporte 24/7 disponible
                        </div>
                    </div>
                </div>
                <div class="contact-form fade-in">
                    <form id="contactForm">
                        <div class="form-group">
                            <input type="text" id="name" name="name" placeholder="Nombre completo" >
                        </div>
                        <div class="form-group">
                            <input type="email" id="email" name="email" placeholder="Correo electrónico" >
                        </div>
                        <div class="form-group">
                            <input type="tel" id="phone" name="phone" placeholder="Teléfono">
                        </div>
                        <div class="form-group">
                            <textarea id="message" name="message" rows="5" placeholder="¿Cómo podemos ayudarte?" ></textarea>
                        </div>
                        <button type="submit" class="submit-btn">Enviar Mensaje</button>
                    </form>
                </div>
            </div>
        </div>
    </section>

    
    <script>
        // Smooth scrolling para los enlaces
        document.addEventListener('DOMContentLoaded', function () {
            const links = document.querySelectorAll('a[href^="#"]');

            links.forEach(link => {
                link.addEventListener('click', function (e) {
                    e.preventDefault();
                    const target = document.querySelector(this.getAttribute('href'));
                    if (target) {
                        target.scrollIntoView({
                            behavior: 'smooth',
                            block: 'start'
                        });
                    }
                });
            });

            // Animación de contadores
            const counters = document.querySelectorAll('.stat-number[data-count]');
            const animateCounter = (counter) => {
                const target = parseInt(counter.getAttribute('data-count'));
                const current = parseInt(counter.textContent);
                const increment = target / 100;

                if (current < target) {
                    counter.textContent = Math.ceil(current + increment);
                    setTimeout(() => animateCounter(counter), 20);
                } else {
                    counter.textContent = target;
                }
            };

            // Intersection Observer para animaciones
            const observer = new IntersectionObserver((entries) => {
                entries.forEach(entry => {
                    if (entry.isIntersecting) {
                        entry.target.classList.add('visible');

                        // Animar contadores cuando entran en vista
                        if (entry.target.classList.contains('stats')) {
                            const counters = entry.target.querySelectorAll('.stat-number[data-count]');
                            counters.forEach(counter => {
                                counter.textContent = '0';
                                setTimeout(() => animateCounter(counter), 500);
                            });
                        }
                    }
                });
            });

            // Observar elementos con animación
            const fadeElements = document.querySelectorAll('.fade-in');
            fadeElements.forEach(el => observer.observe(el));

            // Manejo del formulario
            const contactForm = document.getElementById('contactForm');
            contactForm.addEventListener('submit', function (e) {
                e.preventDefault();

                // Aquí puedes agregar la lógica para enviar el formulario
                // Por ahora, mostraremos un mensaje de confirmación
                const formData = new FormData(this);
                const name = formData.get('name');

                alert(`¡Gracias ${name}! Tu mensaje ha sido enviado. Nos pondremos en contacto contigo pronto.`);

                // Limpiar el formulario
                this.reset();
            });

            // Efecto parallax sutil en el hero
            window.addEventListener('scroll', function () {
                const scrolled = window.pageYOffset;
                const hero = document.querySelector('.hero');
                if (hero) {
                    hero.style.transform = `translateY(${scrolled * 0.5}px)`;
                }
            });

            // Animación de los elementos flotantes
            const floatingElements = document.querySelectorAll('.floating-element');
            floatingElements.forEach((element, index) => {
                element.style.animationDelay = `${index * 2}s`;
            });
        });

        // Función para mostrar/ocultar detalles adicionales de servicios
        function toggleServiceDetails(element) {
            const details = element.querySelector('.service-details');
            if (details) {
                details.style.display = details.style.display === 'none' ? 'block' : 'none';
            }
        }

        // Easter egg: Konami code
        let konamiCode = [];
        const konamiSequence = ['ArrowUp', 'ArrowUp', 'ArrowDown', 'ArrowDown', 'ArrowLeft', 'ArrowRight', 'ArrowLeft', 'ArrowRight', 'KeyB', 'KeyA'];

        document.addEventListener('keydown', function (e) {
            konamiCode.push(e.code);
            if (konamiCode.length > konamiSequence.length) {
                konamiCode.shift();
            }

            if (konamiCode.join('') === konamiSequence.join('')) {
                document.body.style.background = 'linear-gradient(45deg, #ff6b6b, #4ecdc4, #45b7d1, #96ceb4, #ffeaa7)';
                document.body.style.backgroundSize = '400% 400%';
                document.body.style.animation = 'gradientShift 3s ease infinite';

                // Agregar animación CSS dinámicamente
                const style = document.createElement('style');
                style.textContent = `
                    @keyframes gradientShift {
                        0% { background-position: 0% 50%; }
                        50% { background-position: 100% 50%; }
                        100% { background-position: 0% 50%; }
                    }
                `;
                document.head.appendChild(style);

                setTimeout(() => {
                    location.reload();
                }, 5000);
            }
        });
    </script>

</asp:Content>
