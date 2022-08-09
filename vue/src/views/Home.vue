<template>
  <div class="home">
    <h1>Home</h1>
    <p>Welcome to QuizThing!</p>
    <view-card />
  </div>
</template>

<script>
import ViewCard from '../components/viewCard.vue';
export default {
  name: "home",
  components: {ViewCard}
};
</script>
<style>
</style>
