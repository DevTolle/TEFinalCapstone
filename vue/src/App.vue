<!-- Main Application Template. 
     Note that you have classes from bootstrap available to you.
     See https://getbootstrap.com/docs/4.5/getting-started/introduction/ for reference on bootstrap -->
<template>
  <div id="app" class="container"> <!-- If you start to get random styling you don't like, remove container from this div -->  
    <nav-bar />
    <router-view />
  </div>
</template>

<script>
import NavBar from './components/NavBar.vue';

export default {
  components : {
    NavBar,
  
  }
}
</script>

<!-- Application-Wide Styles go here. 
     Any valid CSS or SCSS is allowable here. See https://sass-lang.com/documentation/style-rules for info on SCSS -->
<style lang="scss">

.vsc-initialized{
  background: rgb(188, 145, 228);
  width: 100%;
  
}

.container{
  background: #84a98c;
  margin: 1, blue;
  border: 4mm ridge rgba(211, 220, 50, .6);
  // border: 1rem solid;
}

@import './styles/colors.scss';

// Import the bootstrap styles. If you want to override Bootstrap colors, it needs to happen above this line
@import '../node_modules/bootstrap/scss/bootstrap';

// Your custom styles go below this point
template {
  height: 100vh;
  width: 100vw;
}
</style>